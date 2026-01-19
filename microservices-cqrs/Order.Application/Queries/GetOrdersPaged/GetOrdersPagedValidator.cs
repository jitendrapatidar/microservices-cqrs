using ECom.Application.Queries.GetOrdersPaged;
using FluentValidation;

namespace ECom.Application.Queries.GetOrdersPaged;

public class GetOrdersPagedValidator
    : AbstractValidator<GetOrdersPagedQuery>
{
    public GetOrdersPagedValidator()
    {
        RuleFor(x => x.Page)
            .GreaterThan(0);

        RuleFor(x => x.PageSize)
            .InclusiveBetween(1, 100);
    }
}
