using ApiProjectCamp.WebApi.Entities;
using FluentValidation;

namespace ApiProjectCamp.WebApi.ValidationRules
{
    public class ProductValidator: AbstractValidator<Product>
    {
        public ProductValidator()
        {
            RuleFor(x => x.ProductName).NotEmpty().WithMessage("Məhsulun adını daxil edin!");
            RuleFor(x => x.ProductName).MinimumLength(2).WithMessage("ən azı  2 hərf daxil edin!");
            RuleFor(x => x.ProductName).MaximumLength(50).WithMessage("Cümlə yazmırsan yavaş");

            RuleFor(x => x.Price).NotEmpty().WithMessage("Qiyməti Daxil Edin!").GreaterThan(0).WithMessage("məhsulun Qiyməti 0 ola bilməz!").LessThan(10000).WithMessage("Ev satmırsan biraz daha az!");

            RuleFor(x => x.ProductDescription).NotEmpty().WithMessage("Məhsulun açıqlaması boş ola bilməz!");
        }
    }
}
