namespace UseCases.ProductsUseCases.Interfaces;

public interface ISellProductUseCase
{
    void Execute(string cashierName, int productId, int qtyToSell);
}
