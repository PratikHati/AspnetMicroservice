using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ordering.Application.Features.Orders.Command.CheckoutOrder
{
    public class CheckoutOrderCommandValidator : AbstractValidator<CheckoutOrderCommand>
    {
        public CheckoutOrderCommandValidator()      //this will run before "Command"
        {
            RuleFor(x => x.UserName)
                .NotEmpty().WithMessage("User name should not empty")
                .NotNull()
                .MaximumLength(20).WithMessage("User name should be less than 20 chars");

            RuleFor(x => x.EmailAddress)
                .NotEmpty().WithMessage("Email should not empty");

            RuleFor(x => x.TotalPrice)
                .NotEmpty().WithMessage("Price can not 0")
                .GreaterThan(0).WithMessage("Price should be bigger than 0");
        }
    }
}
