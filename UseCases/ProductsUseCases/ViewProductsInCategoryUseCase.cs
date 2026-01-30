using CoreBusiness;
using UseCases.DataStorePluginInterfaces;
using UseCases.ProductsUseCases.Interfaces;

namespace UseCases.ProductsUseCases;

public class ViewProductsInCategoryUseCase : IViewProductsInCategoryUseCase
{
    private readonly IProductRepository _productRepository;

    public ViewProductsInCategoryUseCase(IProductRepository productRepository)
    {
        _productRepository = productRepository;
    }

    public IEnumerable<Product> Execute(int categoryId)
    {
        return _productRepository.GetProductsByCategoryId(categoryId);
    }
}
