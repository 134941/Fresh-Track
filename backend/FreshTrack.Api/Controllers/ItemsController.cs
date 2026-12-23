using FreshTrack.Api.Data;
using FreshTrack.Api.DTOs.Items;
using FreshTrack.Api.Entities;
using FreshTrack.Api.Enums;
using FreshTrack.Api.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FreshTrack.Api.Controllers;

/// <summary>
/// 物品管理核心接口：增删改查、筛选排序、快捷状态更新、首页统计
/// [Authorize] 贴在类上，表示里面所有接口都必须登录才能访问
/// </summary>
[Authorize]
[ApiController]
[Route("api/[controller]")] // 自动映射为 /api/items
public class ItemsController : ControllerBase
{
    private readonly AppDbContext _db;
    private readonly ICurrentUser _currentUser;

    public ItemsController(AppDbContext db, ICurrentUser currentUser)
    {
        _db = db;
        _currentUser = currentUser;
    }

    /// <summary>
    /// 查询物品列表（支持按分类、使用状态、临期状态、关键词筛选，以及分页）
    /// GET /api/items?category=1&usageStatus=0&expiryState=1&keyword=牛奶&page=1&pageSize=20
    /// </summary>
    [HttpGet]
    public async Task<IActionResult> GetList(
        [FromQuery] ItemCategory? category,
        [FromQuery] UsageStatus? usageStatus = UsageStatus.InUse,
        [FromQuery] bool includeAllUsageStatuses = false,
        [FromQuery] ExpiryState? expiryState = null,
        [FromQuery] string? keyword = null,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20)
    {
        page = Math.Max(1, page);
        pageSize = Math.Clamp(pageSize, 1, 100);

        // 注意：AppDbContext 的全局过滤器已经自动帮你加上了
        //   WHERE UserId = 当前用户 AND DeletedAt IS NULL
        var query = _db.Items.AsNoTracking().AsQueryable();

        if (!includeAllUsageStatuses && usageStatus.HasValue)
        {
            query = query.Where(i => i.UsageStatus == usageStatus.Value);
        }

        if (category.HasValue)
        {
            query = query.Where(i => i.Category == category.Value);
        }

        if (!string.IsNullOrWhiteSpace(keyword))
        {
            var kw = keyword.Trim();
            query = query.Where(i =>
                i.Name.Contains(kw) ||
                (i.Location != null && i.Location.Contains(kw)) ||
                (i.Notes != null && i.Notes.Contains(kw)));
        }

        // 默认按过期日期升序排列（越快过期的排越前面），同日期按 Id 稳定排序
        query = query.OrderBy(i => i.ExpireDate).ThenBy(i => i.Id);

        var today = ExpiryCalculator.GetBeijingToday();

        // 如果未指定按“临期状态”筛选，直接在数据库层完成统计和分页（最高效）
        if (!expiryState.HasValue)
        {
            var totalCount = await query.CountAsync();
            var pageEntities = await query
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            return Ok(new
            {
                items = pageEntities.Select(i => ToResponse(i, today)).ToList(),
                totalCount,
                page,
                pageSize
            });
        }

        // 如果指定了“临期状态”筛选（因每个物品的 NotifyDaysBefore 不同），
        // 先筛选出匹配项再统计总数和分页，保证分页数量 100% 准确
        var candidates = await query.ToListAsync();
        var filtered = candidates
            .Select(i => ToResponse(i, today))
            .Where(r => r.ExpiryState == expiryState.Value)
            .ToList();

        var filteredTotal = filtered.Count;
        var pagedItems = filtered
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToList();

        return Ok(new
        {
            items = pagedItems,
            totalCount = filteredTotal,
            page,
            pageSize
        });
    }

    /// <summary>
    /// 获取首页统计看板：GET /api/items/summary
    /// </summary>
    [HttpGet("summary")]
    public async Task<IActionResult> GetSummary()
    {
        var today = ExpiryCalculator.GetBeijingToday();

        // 只查询“使用中”物品的过期日期和预警天数两列，减少数据读取量
        var inUseItems = await _db.Items
            .AsNoTracking()
            .Where(i => i.UsageStatus == UsageStatus.InUse)
            .Select(i => new { i.ExpireDate, i.NotifyDaysBefore })
            .ToListAsync();

        int expiringSoon = 0;
        int expired = 0;

        foreach (var item in inUseItems)
        {
            var (_, state) = ExpiryCalculator.Calculate(item.ExpireDate, item.NotifyDaysBefore, today);
            if (state == ExpiryState.Expired)
            {
                expired++;
            }
            else if (state == ExpiryState.ExpiringSoon)
            {
                expiringSoon++;
            }
        }

        return Ok(new ItemSummaryResponse
        {
            TotalInUse = inUseItems.Count,
            ExpiringSoonCount = expiringSoon,
            ExpiredCount = expired
        });
    }

    /// <summary>
    /// 获取单个物品详情：GET /api/items/{id}
    /// </summary>
    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id)
    {
        // 因全局过滤器生效，若物品不存在或属于其他用户，都会返回 null -> 统一 404
        var item = await _db.Items.AsNoTracking().FirstOrDefaultAsync(i => i.Id == id);
        if (item is null)
        {
            return NotFound(new ProblemDetails
            {
                Title = "物品不存在",
                Detail = $"未找到编号为 {id} 的物品。",
                Status = StatusCodes.Status404NotFound
            });
        }

        return Ok(ToResponse(item, ExpiryCalculator.GetBeijingToday()));
    }

    /// <summary>
    /// 新增物品：POST /api/items
    /// </summary>
    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateItemRequest request)
    {
        if (_currentUser.UserId is null)
        {
            return Unauthorized();
        }

        var now = DateTime.UtcNow;
        var item = new Item
        {
            // 安全关键：UserId 强制从服务端 JWT 读取，绝不接受前端传入
            UserId = _currentUser.UserId.Value,
            Name = request.Name.Trim(),
            Category = request.Category!.Value,
            Location = string.IsNullOrWhiteSpace(request.Location) ? null : request.Location.Trim(),
            Quantity = request.Quantity,
            Unit = request.Unit.Trim(),
            ExpireDate = request.ExpireDate!.Value,
            NotifyDaysBefore = request.NotifyDaysBefore,
            UsageStatus = UsageStatus.InUse,
            Notes = string.IsNullOrWhiteSpace(request.Notes) ? null : request.Notes.Trim(),
            CreatedAt = now,
            UpdatedAt = now
        };

        _db.Items.Add(item);
        await _db.SaveChangesAsync();

        var response = ToResponse(item, ExpiryCalculator.GetBeijingToday());
        return CreatedAtAction(nameof(GetById), new { id = item.Id }, response);
    }

    /// <summary>
    /// 修改物品信息：PUT /api/items/{id}
    /// </summary>
    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, [FromBody] UpdateItemRequest request)
    {
        var item = await _db.Items.FirstOrDefaultAsync(i => i.Id == id);
        if (item is null)
        {
            return NotFound(new ProblemDetails
            {
                Title = "物品不存在",
                Detail = $"未找到编号为 {id} 的物品。",
                Status = StatusCodes.Status404NotFound
            });
        }

        item.Name = request.Name.Trim();
        item.Category = request.Category!.Value;
        item.Location = string.IsNullOrWhiteSpace(request.Location) ? null : request.Location.Trim();
        item.Quantity = request.Quantity;
        item.Unit = request.Unit.Trim();
        item.ExpireDate = request.ExpireDate!.Value;
        item.NotifyDaysBefore = request.NotifyDaysBefore;
        item.Notes = string.IsNullOrWhiteSpace(request.Notes) ? null : request.Notes.Trim();
        item.UpdatedAt = DateTime.UtcNow;

        await _db.SaveChangesAsync();

        return Ok(ToResponse(item, ExpiryCalculator.GetBeijingToday()));
    }

    /// <summary>
    /// 快捷更新使用状态（如点击“已用完”/“已丢弃”）：PATCH /api/items/{id}/usage-status
    /// </summary>
    [HttpPatch("{id:int}/usage-status")]
    public async Task<IActionResult> UpdateUsageStatus(int id, [FromBody] UpdateUsageStatusRequest request)
    {
        var item = await _db.Items.FirstOrDefaultAsync(i => i.Id == id);
        if (item is null)
        {
            return NotFound(new ProblemDetails
            {
                Title = "物品不存在",
                Detail = $"未找到编号为 {id} 的物品。",
                Status = StatusCodes.Status404NotFound
            });
        }

        item.UsageStatus = request.UsageStatus!.Value;
        item.UpdatedAt = DateTime.UtcNow;

        await _db.SaveChangesAsync();

        return Ok(ToResponse(item, ExpiryCalculator.GetBeijingToday()));
    }

    /// <summary>
    /// 软删除物品：DELETE /api/items/{id}
    /// 不会真的从数据库抹除，而是标记删除时间，随后全局过滤器自动将其隐藏
    /// </summary>
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var item = await _db.Items.FirstOrDefaultAsync(i => i.Id == id);
        if (item is null)
        {
            return NotFound(new ProblemDetails
            {
                Title = "物品不存在",
                Detail = $"未找到编号为 {id} 的物品。",
                Status = StatusCodes.Status404NotFound
            });
        }

        item.DeletedAt = DateTime.UtcNow;
        item.UpdatedAt = DateTime.UtcNow;

        await _db.SaveChangesAsync();

        return NoContent(); // 204 No Content：删除成功且无需返回内容
    }

    /// <summary>
    /// 将数据库实体转换成返回给前端的 DTO，并顺便算好剩余天数和临期状态
    /// </summary>
    private static ItemResponse ToResponse(Item item, DateOnly today)
    {
        var (daysRemaining, expiryState) = ExpiryCalculator.Calculate(
            item.ExpireDate,
            item.NotifyDaysBefore,
            today);

        return new ItemResponse
        {
            Id = item.Id,
            Name = item.Name,
            Category = item.Category,
            Location = item.Location,
            Quantity = item.Quantity,
            Unit = item.Unit,
            ExpireDate = item.ExpireDate,
            NotifyDaysBefore = item.NotifyDaysBefore,
            UsageStatus = item.UsageStatus,
            Notes = item.Notes,
            DaysRemaining = daysRemaining,
            ExpiryState = expiryState,
            CreatedAt = item.CreatedAt,
            UpdatedAt = item.UpdatedAt
        };
    }
}
