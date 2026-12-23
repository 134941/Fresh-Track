using Microsoft.AspNetCore.Mvc;

namespace FreshTrack.Api.Controllers;

/// <summary>
/// 健康检查接口：用来确认后端服务是否正常启动
/// </summary>
[ApiController]
[Route("api/[controller]")] // 自动映射为 /api/health
public class HealthController : ControllerBase
{
    [HttpGet] // 响应 GET /api/health 请求
    public IActionResult Get()
    {
        return Ok(new
        {
            service = "FreshTrack API",
            status = "running",
            serverTimeUtc = DateTime.UtcNow
        });
    }
}
