using CoreBusiness;

namespace UseCases.ProductsUseCases.Interfaces;

public interface IViewSelectedProductUseCase
{
    Product? Execute(int productId);
}
