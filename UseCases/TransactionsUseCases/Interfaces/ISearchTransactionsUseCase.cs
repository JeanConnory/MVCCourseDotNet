using CoreBusiness;

namespace UseCases.TransactionsUseCases.Interfaces;

public interface ISearchTransactionsUseCase
{
    IEnumerable<Transaction> Execute(string cashierName, DateTime startDate, DateTime endDate);
}
