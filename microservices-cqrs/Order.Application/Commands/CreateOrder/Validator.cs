using FluentValidation;

namespace ECom.Application.Commands.CreateOrder;

public class Validator : AbstractValidator<CreateOrderCommand>
{
    public Validator()
    {
        RuleFor(x => x.CustomerName)
            .NotEmpty()
            .MinimumLength(3);

        RuleFor(x => x.TotalAmount)
            .GreaterThan(0);
    }
}
