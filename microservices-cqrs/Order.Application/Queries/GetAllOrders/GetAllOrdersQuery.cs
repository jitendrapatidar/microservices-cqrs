using ECom.Application.Queries.DTO;
using MediatR;

namespace ECom.Application.Queries.GetAllOrders;

public record GetAllOrdersQuery() : IRequest<List<OrderDto>>;


 