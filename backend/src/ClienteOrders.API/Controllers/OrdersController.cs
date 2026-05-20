using ClienteOrders.Application.Orders.Commands.Cancel;
using ClienteOrders.Application.Orders.Commands.Complete;
using ClienteOrders.Application.Orders.Commands.Create;
using ClienteOrders.Application.Orders.Commands.Delete;
using ClienteOrders.Application.Orders.Commands.Update;
using ClienteOrders.Application.Orders.DTOs;
using ClienteOrders.Application.Orders.Queries.GetAll;
using ClienteOrders.Application.Orders.Queries.GetById;
using ClienteOrders.Domain.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ClienteOrders.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class OrdersController : ControllerBase
{
    private readonly ICancelOrderCommandHandler _cancelHandler;
    private readonly ICompleteOrderCommandHandler _completeHandler;
    private readonly ICreateOrderCommandHandler _createHandler;
    private readonly IDeleteOrderCommandHandler _deleteHandler;
    private readonly IGetAllOrdersQueryHandler _getAllHandler;
    private readonly IGetOrderByIdQueryHandler _getByIdHandler;
    private readonly IUpdateOrderCommandHandler _updateHandler;

    public OrdersController(
        IGetAllOrdersQueryHandler getAllHandler,
        IGetOrderByIdQueryHandler getByIdHandler,
        ICreateOrderCommandHandler createHandler,
        IUpdateOrderCommandHandler updateHandler,
        IDeleteOrderCommandHandler deleteHandler,
        ICompleteOrderCommandHandler completeHandler,
        ICancelOrderCommandHandler cancelHandler)
    {
        _getAllHandler = getAllHandler;
        _getByIdHandler = getByIdHandler;
        _createHandler = createHandler;
        _updateHandler = updateHandler;
        _deleteHandler = deleteHandler;
        _completeHandler = completeHandler;
        _cancelHandler = cancelHandler;
    }

    [HttpGet]
    [ProducesResponseType(typeof(IReadOnlyList<OrderDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<IReadOnlyList<OrderDto>>> GetAll(
        [FromQuery] OrderStatus? status,
        [FromQuery] Guid? customerId,
        [FromQuery] DateTime? dateFrom,
        [FromQuery] DateTime? dateTo,
        CancellationToken cancellationToken)
    {
        var result = await _getAllHandler.HandleAsync(
            new GetAllOrdersQuery(status, customerId, dateFrom, dateTo),
            cancellationToken);

        return Ok(result);
    }

    [HttpGet("{id:guid}")]
    [ProducesResponseType(typeof(OrderDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<OrderDto>> GetById(
        Guid id,
        CancellationToken cancellationToken)
    {
        var result = await _getByIdHandler.HandleAsync(
            new GetOrderByIdQuery(id),
            cancellationToken);

        return Ok(result);
    }

    [HttpPost]
    [ProducesResponseType(typeof(OrderDto), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
    public async Task<ActionResult<OrderDto>> Create(
        CreateOrderCommand command,
        CancellationToken cancellationToken)
    {
        var result = await _createHandler.HandleAsync(command, cancellationToken);

        return CreatedAtAction(nameof(GetById), new { id = result.Id }, result);
    }

    [HttpPut("{id:guid}")]
    [ProducesResponseType(typeof(OrderDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
    public async Task<ActionResult<OrderDto>> Update(
        Guid id,
        UpdateOrderRequest request,
        CancellationToken cancellationToken)
    {
        var command = new UpdateOrderCommand(
            id,
            request.CustomerId,
            request.OrderDate,
            request.Notes,
            request.Items);

        var result = await _updateHandler.HandleAsync(command, cancellationToken);

        return Ok(result);
    }

    [HttpPost("{id:guid}/complete")]
    [ProducesResponseType(typeof(OrderDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<OrderDto>> Complete(
        Guid id,
        CancellationToken cancellationToken)
    {
        var result = await _completeHandler.HandleAsync(
            new CompleteOrderCommand(id),
            cancellationToken);

        return Ok(result);
    }

    [HttpPost("{id:guid}/cancel")]
    [ProducesResponseType(typeof(OrderDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<OrderDto>> Cancel(
        Guid id,
        CancellationToken cancellationToken)
    {
        var result = await _cancelHandler.HandleAsync(
            new CancelOrderCommand(id),
            cancellationToken);

        return Ok(result);
    }

    [HttpDelete("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(
        Guid id,
        CancellationToken cancellationToken)
    {
        await _deleteHandler.HandleAsync(new DeleteOrderCommand(id), cancellationToken);

        return NoContent();
    }
}
