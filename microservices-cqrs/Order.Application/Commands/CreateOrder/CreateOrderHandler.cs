using ECom.Application.Commands.CreateOrder;
using ECom.Application.Interfaces.Services;
using MediatR;
 

namespace ECom.Application.Commands.CreateOrder;

public class CreateOrderHandler : IRequestHandler<CreateOrderCommand, Guid>
{
    private readonly IOrderService _orderService;

    public CreateOrderHandler(IOrderService orderService)
    {
        _orderService = orderService;
    }

    public async Task<Guid> Handle(CreateOrderCommand request, CancellationToken cancellationToken)
    {
        return await _orderService.CreateOrderAsync(
            request.CustomerName,
            request.TotalAmount);
    }
}



