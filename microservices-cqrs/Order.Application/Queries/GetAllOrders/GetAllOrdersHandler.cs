
//ECom.Application.Queries.GetAllOrders
using ECom.Application.Interfaces.Services;
using ECom.Application.Queries.DTO;
using MediatR;


namespace ECom.Application.Queries.GetAllOrders;

public class GetAllOrdersHandler
    : IRequestHandler<GetAllOrdersQuery, List<OrderDto>>
{
    private readonly IOrderService _orderService;

    public GetAllOrdersHandler(IOrderService orderService)
    {
        _orderService = orderService;
    }

    public async Task<List<OrderDto>> Handle(
        GetAllOrdersQuery request,
        CancellationToken cancellationToken)
    {
        var orders = await _orderService.GetOrdersAsync();

        return orders.Select(o => new OrderDto
        {
            Id = o.Id,
            CustomerName = o.CustomerName.Value,
            Amount = o.TotalPrice.Amount,
            Currency = o.TotalPrice.Currency,
            CreatedAt = o.CreatedAt
        }).ToList();
    }
}
