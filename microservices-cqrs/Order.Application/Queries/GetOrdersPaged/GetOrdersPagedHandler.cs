using ECom.Application.Common;
using ECom.Application.Interfaces.Services;
using ECom.Application.Queries.DTO;
using ECom.Application.Queries.GetOrdersPaged;
using MediatR;


namespace ECom.Application.Queries.GetOrdersPaged;

public class GetOrdersPagedHandler
    : IRequestHandler<GetOrdersPagedQuery, PagedResult<OrderDto>>
{
    private readonly IOrderService _orderService;

    public GetOrdersPagedHandler(IOrderService orderService)
    {
        _orderService = orderService;
    }

    public async Task<PagedResult<OrderDto>> Handle(
        GetOrdersPagedQuery request,
        CancellationToken cancellationToken)
    {
        var orders = await _orderService
            .GetPagedOrdersAsync(request.Page, request.PageSize);

        var total = await _orderService.GetTotalCountAsync();

        return new PagedResult<OrderDto>
        {
            Items = orders.Select(o => new OrderDto
            {
                Id = o.Id,
                CustomerName = o.CustomerName.Value,
                Amount = o.TotalPrice.Amount,
                Currency = o.TotalPrice.Currency,
                CreatedAt = o.CreatedAt
            }).ToList(),

            TotalCount = total,
            Page = request.Page,
            PageSize = request.PageSize
        };
    }
}
