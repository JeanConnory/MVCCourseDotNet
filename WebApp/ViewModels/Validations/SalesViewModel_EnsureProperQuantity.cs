using System.ComponentModel.DataAnnotations;
using UseCases.ProductsUseCases.Interfaces;

namespace WebApp.ViewModels.Validations;

public class SalesViewModel_EnsureProperQuantity : ValidationAttribute
{
    protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
    {
        var salesViewModel = validationContext.ObjectInstance as SalesViewModel;

        if (salesViewModel != null)
        {
            if (salesViewModel.QuantityToSell <= 0)
            {
                return new ValidationResult("Quantity to sell must be greater than zero.");
            }
            else
            {
                var getProductByIdUseCase = validationContext.GetService(typeof(IViewSelectedProductUseCase)) as IViewSelectedProductUseCase;

                if (getProductByIdUseCase != null)
                {
                    var product = getProductByIdUseCase.Execute(salesViewModel.SelectedProductId);
                    if (product != null)
                    {
                        if (product.Quantity < salesViewModel.QuantityToSell)
                            return new ValidationResult($"{product.Name} only has {product.Quantity} left. It is not enough.");
                    }
                    else
                    {
                        return new ValidationResult("The selected product doesn't exist.");
                    }
                }

                //var product = ProductsRepository.GetProductById(salesViewModel.SelectedProductId);
                //if (product != null)
                //{
                //    if (product.Quantity < salesViewModel.QuantityToSell)
                //    {
                //        return new ValidationResult($"Insufficient stock. Available stock for {product.Name} is {product.Quantity}.");
                //    }
                //}
                //else
                //{
                //    return new ValidationResult("Selected product does not exist.");
                //}
            }
        }
        return ValidationResult.Success;
    }
}
