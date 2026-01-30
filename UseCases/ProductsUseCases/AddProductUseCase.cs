using CoreBusiness;
using UseCases.DataStorePluginInterfaces;
using UseCases.ProductsUseCases.Interfaces;

namespace UseCases.ProductsUseCases;

public class AddProductUseCase : IAddProductUseCase
{
    private readonly IProductRepository _productRepository;

    public AddProductUseCase(IProductRepository productRepository)
    {
        _productRepository = productRepository;
    }

    public void Execute(Product product)
    {
        _productRepository.AddProduct(product);
    }
}
