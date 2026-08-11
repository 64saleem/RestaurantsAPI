using FluentValidation;
using Microsoft.IdentityModel.Tokens;

namespace Application.Restaurants.Commands.Update
{
    public class UpdateRestaurantCommandValidator: AbstractValidator<UpdateRestaurantCommand>
    {
        private List<string> validCategories = new List<string> { "Italian", "Chinese", "Mexican", "Indian", "American" };

        public UpdateRestaurantCommandValidator()
        {

            RuleFor(x => x.Name).NotEmpty().WithMessage("Name is required.")
                    .Length(4, 50).WithMessage("Name must be between 4 and 50 characters.");
            RuleFor(x => x.Description)
                .MaximumLength(500).WithMessage("Description cannot exceed 500 characters.");
            RuleFor(x => x.Category)
                .NotEmpty().WithMessage("Category is required.")
                .Must(x => validCategories.Contains(x)).WithMessage("Category must be one of the following: " + string.Join(", ", validCategories));

        }
    }
}
