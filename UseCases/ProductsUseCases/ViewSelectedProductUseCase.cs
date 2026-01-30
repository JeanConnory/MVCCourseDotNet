using CoreBusiness;
using UseCases.DataStorePluginInterfaces;
using UseCases.ProductsUseCases.Interfaces;

namespace UseCases.ProductsUseCases;

public class ViewSelectedProductUseCase : IViewSelectedProductUseCase
{
    private readonly IProductRepository _productRepository;

    public ViewSelectedProductUseCase(IProductRepository productRepository)
    {
        _productRepository = productRepository;
    }

    public Product? Execute(int productId)
    {
        return _productRepository.GetProductById(productId);
    }
}
