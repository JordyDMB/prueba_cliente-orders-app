using ClienteOrders.API.Services;
using ClienteOrders.Application.Dashboard.DTOs;
using ClienteOrders.Application.Dashboard.Queries.GetStatistics;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ClienteOrders.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class DashboardController : ControllerBase
{
    private readonly IGetDashboardStatisticsQueryHandler _statisticsHandler;
    private readonly IAuthServiceClient _authServiceClient;

    public DashboardController(
        IGetDashboardStatisticsQueryHandler statisticsHandler,
        IAuthServiceClient authServiceClient)
    {
        _statisticsHandler = statisticsHandler;
        _authServiceClient = authServiceClient;
    }

    [HttpGet("statistics")]
    [ProducesResponseType(typeof(DashboardStatisticsDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<DashboardStatisticsDto>> GetStatistics(
        [FromQuery] DateTime? dateFrom,
        [FromQuery] DateTime? dateTo,
        CancellationToken cancellationToken)
    {
        var result = await _statisticsHandler.HandleAsync(
            new GetDashboardStatisticsQuery(dateFrom, dateTo),
            cancellationToken);

        return Ok(result);
    }

    /// <summary>
    /// Obtiene la identidad del usuario autenticado llamando al microservicio Auth via REST.
    /// Demuestra la comunicacion entre microservicios.
    /// </summary>
    [HttpGet("current-user")]
    [ProducesResponseType(typeof(CurrentUserDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<CurrentUserDto>> GetCurrentUser(CancellationToken cancellationToken)
    {
        var bearerToken = Request.Headers.Authorization.ToString();
        var user = await _authServiceClient.GetCurrentUserAsync(bearerToken, cancellationToken);
        return user is null ? Unauthorized() : Ok(user);
    }
}
