using CoreBusiness;
using Microsoft.EntityFrameworkCore;
using UseCases.DataStorePluginInterfaces;

namespace Plugins.DataStore.SQL;

public class TransactionSQLRepository : ITransactionRepository
{
    private readonly MarketContext _db;

    public TransactionSQLRepository(MarketContext db)
    {
        _db = db;
    }

    public void Add(string cashierName, int productId, string productName, double price, int beforeQty, int soldQty)
    {
        var transaction = new Transaction
        {
            ProductId = productId,
            ProductName = productName,
            TimeStamp = DateTime.Now,
            Price = price,
            BeforeQty = beforeQty,
            SoldQty = soldQty,
            CashierName = cashierName,
        };

        _db.Transactions.Add(transaction);
        _db.SaveChanges();
    }

    public IEnumerable<Transaction> GetByDayAndCashier(string cashierName, DateTime date)
    {
        if (string.IsNullOrWhiteSpace(cashierName))
        {
            return _db.Transactions
                .Where(t => t.TimeStamp.Date == date.Date)
                .ToList();
        }
        else
        {
            return _db.Transactions
                .Where(t => EF.Functions.Like(t.CashierName, $"%{cashierName}%") &&
                t.TimeStamp.Date == date.Date)
                .ToList();
        }
    }

    public IEnumerable<Transaction> Search(string cashierName, DateTime startDate, DateTime endDate)
    {
        if (string.IsNullOrWhiteSpace(cashierName))
        {
            return _db.Transactions
                .Where(t => t.TimeStamp.Date >= startDate.Date && t.TimeStamp.Date <= endDate)
                .ToList();
        }
        else
        {
            return _db.Transactions
                .Where(t => EF.Functions.Like(t.CashierName, $"%{cashierName}%") &&
                t.TimeStamp.Date >= startDate.Date &&
                t.TimeStamp.Date <= endDate.Date)
                .ToList();
        }
    }
}
