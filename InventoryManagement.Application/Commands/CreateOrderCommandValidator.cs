using FluentValidation;

namespace InventoryManagement.Application.Commands;

public class CreateOrderCommandValidator : AbstractValidator<CreateOrderCommand>
{
    public CreateOrderCommandValidator()
    {
        RuleFor(x => x.CustomerId)
            .NotEmpty();

        RuleFor(x => x.Products)
            .NotEmpty();

        RuleForEach(x => x.Products).ChildRules(items =>
        {
            items.RuleFor(x => x.ProductId)
                .NotEmpty();

            items.RuleFor(x => x.Quantity)
                .GreaterThan(0);
        });
    }
}