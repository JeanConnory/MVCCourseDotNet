using CoreBusiness;

namespace UseCases.ProductsUseCases.Interfaces;

public interface IViewProductsInCategoryUseCase
{
    IEnumerable<Product> Execute(int categoryId);
}
