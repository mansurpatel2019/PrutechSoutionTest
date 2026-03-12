using DemoAPI.DTOs.Expense;
using FluentValidation;

namespace DemoAPI.Validator.Expense
{
    public class UpdateExpenseValidator:AbstractValidator<UpdateExpenseDTO>
    {
        public UpdateExpenseValidator() 
        {
            RuleFor(x => x.Amount).GreaterThan(0);

            RuleFor(x => x.CategoryId).GreaterThan(0);

            RuleFor(x => x.ExpenseDate).NotEmpty();
        }
      
    }
}
