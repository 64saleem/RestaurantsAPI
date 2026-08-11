
using FluentValidation;

namespace Application.Restaurants.Commands.Create
{
    public class CreateRestaurantCommandValidator:AbstractValidator<CreateRestaurantCommand>
    {
        public CreateRestaurantCommandValidator()
        {
            RuleFor(x => x.Name).NotNull().NotEmpty().WithMessage("Name is required.")
                .Length(4,50).WithMessage("Name cannot exceed 100 characters.");
            RuleFor(x => x.Description)
                .MaximumLength(500).WithMessage("Description cannot exceed 500 characters.");
            RuleFor(x => x.Category)
                .NotEmpty().WithMessage("Category is required.")
                .MaximumLength(50).WithMessage("Category cannot exceed 50 characters.");
            RuleFor(x => x.Email).
                EmailAddress().WithMessage("Invalid email address.");
            RuleFor(x => x.Phone).
               MaximumLength(10);
        }
    }
}
