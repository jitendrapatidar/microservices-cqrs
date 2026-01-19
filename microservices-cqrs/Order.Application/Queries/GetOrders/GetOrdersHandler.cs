using ECom.Application.Interfaces.Services;
using ECom.Application.Queries.GetOrders;
using MediatR;


namespace ECom.Application.Queries.GetOrders;

public class GetOrdersHandler : IRequestHandler<GetOrdersQuery, List<OrderDto>>
{
    private readonly IOrderService _orderService;

    public GetOrdersHandler(IOrderService orderService)
    {
        _orderService = orderService;
    }

    public async Task<List<OrderDto>> Handle(GetOrdersQuery request, CancellationToken cancellationToken)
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
