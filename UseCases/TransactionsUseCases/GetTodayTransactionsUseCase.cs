using CoreBusiness;
using UseCases.DataStorePluginInterfaces;
using UseCases.TransactionsUseCases.Interfaces;

namespace UseCases.TransactionsUseCases;

public class GetTodayTransactionsUseCase : IGetTodayTransactionsUseCase
{
    private readonly ITransactionRepository _transactionRepository;

    public GetTodayTransactionsUseCase(ITransactionRepository transactionRepository)
    {
        _transactionRepository = transactionRepository;
    }

    public IEnumerable<Transaction> Execute(string cashierName)
    {
        return _transactionRepository.GetByDayAndCashier(cashierName, DateTime.Now);
    }
}
