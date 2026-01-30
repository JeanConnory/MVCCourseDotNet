using CoreBusiness;

namespace UseCases.TransactionsUseCases.Interfaces;

public interface IGetTodayTransactionsUseCase
{
    IEnumerable<Transaction> Execute(string cashierName);
}
