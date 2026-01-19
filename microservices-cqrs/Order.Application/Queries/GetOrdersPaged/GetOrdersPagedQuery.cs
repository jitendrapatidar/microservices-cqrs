using ECom.Application.Common;
using ECom.Application.Queries.DTO;
using MediatR;

namespace ECom.Application.Queries.GetOrdersPaged;

public record GetOrdersPagedQuery(int Page, int PageSize)
    : IRequest<PagedResult<OrderDto>>;
