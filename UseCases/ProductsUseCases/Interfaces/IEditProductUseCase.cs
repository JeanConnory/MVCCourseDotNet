using CoreBusiness;

namespace UseCases.ProductsUseCases.Interfaces;

public interface IEditProductUseCase
{
    void Execute(int productId, Product product);
}
