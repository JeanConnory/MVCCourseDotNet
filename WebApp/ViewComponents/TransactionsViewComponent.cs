using Microsoft.AspNetCore.Mvc;
using UseCases.TransactionsUseCases.Interfaces;

namespace WebApp.ViewComponents;

[ViewComponent]
public class TransactionsViewComponent : ViewComponent
{
    private readonly IGetTodayTransactionsUseCase _getTodayTransactionsUseCase;

    public TransactionsViewComponent(IGetTodayTransactionsUseCase getTodayTransactionsUseCase)
    {
        _getTodayTransactionsUseCase = getTodayTransactionsUseCase;
    }

    public IViewComponentResult Invoke(string userName)
    {
        var transactions = _getTodayTransactionsUseCase.Execute(userName); //TransactionsRepository.GetByDayAndCashier(userName, DateTime.Now);
        return View(transactions);
    }
}
