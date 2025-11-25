using FluentValidation;
using InputValidationDemo.Models;

namespace InputValidationDemo.Validator
{
    public class ProductValidator : AbstractValidator<Product>
    {
        //Định nghĩa các rules cho từng thuộc tính
        public ProductValidator() {
            RuleFor(p => p.Price).GreaterThan(0).WithMessage("Gia phai > 0");
        }
    }
}
