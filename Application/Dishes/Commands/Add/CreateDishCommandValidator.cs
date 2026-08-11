using Application.Dishes.DTO;
using Application.DTO;
using FluentValidation;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Dishes.Commands.Add
{
    public class CreateDishCommandValidator:AbstractValidator<CreateDishCommand>
    {
        public CreateDishCommandValidator() {
            RuleForEach(d => d.Dishes).SetValidator(new DishDtoValidator());
        }
    }
}
