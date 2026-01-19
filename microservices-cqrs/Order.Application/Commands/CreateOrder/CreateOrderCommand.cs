using MediatR;

namespace ECom.Application.Commands.CreateOrder;

public record CreateOrderCommand(
    string CustomerName,
    decimal TotalAmount
) : IRequest<Guid>;
