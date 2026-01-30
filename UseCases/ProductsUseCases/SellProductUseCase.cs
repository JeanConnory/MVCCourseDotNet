using UseCases.DataStorePluginInterfaces;
using UseCases.ProductsUseCases.Interfaces;
using UseCases.TransactionsUseCases.Interfaces;

namespace UseCases.ProductsUseCases;

public class SellProductUseCase : ISellProductUseCase
{
    private readonly IProductRepository _productRepository;
    private readonly IRecordTransactionUseCase _recordTransactionUseCase;

    public SellProductUseCase(IProductRepository productRepository, IRecordTransactionUseCase recordTransactionUseCase)
    {
        _productRepository = productRepository;
        _recordTransactionUseCase = recordTransactionUseCase;
    }

    public void Execute(string cashierName, int productId, int qtyToSell)
    {
        var product = _productRepository.GetProductById(productId);

        if (product == null)
            return;

        _recordTransactionUseCase.Execute(cashierName, productId, qtyToSell);
        product.Quantity -= qtyToSell;
        _productRepository.UpdateProduct(productId, product);
    }
}
