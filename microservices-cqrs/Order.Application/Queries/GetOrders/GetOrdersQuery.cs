using MediatR;

namespace ECom.Application.Queries.GetOrders;

public record GetAllOrdersQuery() : IRequest<List<OrderDto>>;
public record GetOrdersQuery(int Page, int PageSize) : IRequest<List<OrderDto>>;