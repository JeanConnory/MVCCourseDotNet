using UseCases.DataStorePluginInterfaces;
using UseCases.TransactionsUseCases.Interfaces;

namespace UseCases.TransactionsUseCases;

public class RecordTransactionUseCase : IRecordTransactionUseCase
{
    private readonly ITransactionRepository _transactionRepository;
    private readonly IProductRepository _productRepository;

    public RecordTransactionUseCase(ITransactionRepository transactionRepository, IProductRepository productRepository)
    {
        _transactionRepository = transactionRepository;
        _productRepository = productRepository;
    }

    public void Execute(string cashierName, int productId, int qty)
    {
        var product = _productRepository.GetProductById(productId);

        if (product != null)
            _transactionRepository.Add(cashierName, productId, product.Name,
                product.Price.HasValue ? product.Price.Value : 0,
                product.Quantity.HasValue ? product.Quantity.Value : 0,
                qty);
    }
}
