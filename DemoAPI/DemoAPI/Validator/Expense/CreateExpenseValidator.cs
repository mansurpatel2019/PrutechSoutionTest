using DemoAPI.DTOs.Expense;
using FluentValidation;

namespace DemoAPI.Validator.Expense
{
    public class CreateExpenseValidator:AbstractValidator<CreateExpenseDTO>
    {
        public CreateExpenseValidator() 
        {
            RuleFor(x=>x.Amount).GreaterThan(0).WithMessage("Amount must be greater than zero");
            RuleFor(x => x.ExpenseDate).NotEmpty().WithMessage("Expense date is required");
            RuleFor(x => x.CategoryId).GreaterThan(0).WithMessage("Valid CategoryId is required");
            RuleFor(x => x.UserId).GreaterThan(0).WithMessage("Valid UserId is required");
            RuleFor(x => x.Description).MaximumLength(200).WithMessage("Description cannot exceed 200 characters");
        }
    }
}
