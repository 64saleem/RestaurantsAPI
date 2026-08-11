using Application.DTO;
using FluentValidation;

namespace Application.Dishes.DTO
{
    public class DishDtoValidator:AbstractValidator<DishDto>
    {

        public DishDtoValidator()
        {
            RuleFor(d => d.Name).NotEmpty().WithMessage("Dish Name is Required").
                Length(2, 100).WithMessage("Dish Name must be between 2 and 100 characters");
            RuleFor(d => d.Price).GreaterThan(0).WithMessage("Price must be greater than 0");
            RuleFor(d => d.Calories).GreaterThan(0).WithMessage("Calories must be greater than 0");
        }
    }
}
