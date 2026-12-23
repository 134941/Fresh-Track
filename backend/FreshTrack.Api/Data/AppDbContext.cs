using FreshTrack.Api.Entities;
using FreshTrack.Api.Services;
using Microsoft.EntityFrameworkCore;

namespace FreshTrack.Api.Data;

/// <summary>
/// 数据库上下文（可以理解成“数据库的遥控器”）
/// 通过它可以对 Users 和 Items 两张表做增删改查
/// </summary>
public class AppDbContext : DbContext
{
    private readonly ICurrentUser? _currentUser;

    // 供全局查询过滤器读取当前登录用户 ID
    private int? CurrentUserId => _currentUser?.UserId;

    public AppDbContext(
        DbContextOptions<AppDbContext> options,
        ICurrentUser? currentUser = null) : base(options)
    {
        _currentUser = currentUser;
    }

    // 这两个 DbSet 就对应数据库里的两张表
    public DbSet<User> Users => Set<User>();
    public DbSet<Item> Items => Set<Item>();

    /// <summary>
    /// 在这里精细配置数据库表的约束、索引和过滤规则
    /// </summary>
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // 1. 配置 Users 表
        modelBuilder.Entity<User>(entity =>
        {
            entity.Property(u => u.Username)
                .IsRequired()
                .HasMaxLength(50);

            entity.Property(u => u.PasswordHash)
                .IsRequired()
                .HasMaxLength(255);

            // 用户名必须唯一（不能有两个一模一样的用户名）
            entity.HasIndex(u => u.Username)
                .IsUnique();
        });

        // 2. 配置 Items 表
        modelBuilder.Entity<Item>(entity =>
        {
            entity.Property(i => i.Name)
                .IsRequired()
                .HasMaxLength(100);

            entity.Property(i => i.Location)
                .HasMaxLength(50);

            entity.Property(i => i.Unit)
                .IsRequired()
                .HasMaxLength(20);

            entity.Property(i => i.Notes)
                .HasMaxLength(500);

            // 建立外键关系：一个 User 有多个 Item，删除 User 时级联删除其物品
            entity.HasOne(i => i.User)
                .WithMany(u => u.Items)
                .HasForeignKey(i => i.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            // 联合索引（采纳 GPT 建议）：加速“查某用户的在用物品并按过期日期排序”
            entity.HasIndex(i => new { i.UserId, i.UsageStatus, i.ExpireDate, i.Id });

            // 全局查询过滤器（安全总开关）：
            // 1. 自动隐藏已软删除的物品（DeletedAt == null）
            // 2. 自动限制只能查当前登录用户的物品（UserId == CurrentUserId），彻底防止越权偷看
            entity.HasQueryFilter(i => i.DeletedAt == null && i.UserId == CurrentUserId);
        });
    }
}
