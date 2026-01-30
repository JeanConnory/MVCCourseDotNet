using CoreBusiness;

namespace UseCases.ProductsUseCases.Interfaces;

public interface IAddProductUseCase
{
    void Execute(Product product);
}
