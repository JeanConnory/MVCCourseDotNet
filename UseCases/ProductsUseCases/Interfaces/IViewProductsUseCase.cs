using CoreBusiness;

namespace UseCases.ProductsUseCases.Interfaces;

public interface IViewProductsUseCase
{
    IEnumerable<Product> Execute(bool loadCategory = false);
}
