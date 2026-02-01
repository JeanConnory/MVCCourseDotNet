using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using UseCases.TransactionsUseCases.Interfaces;
using WebApp.ViewModels;

namespace WebApp.Controllers;

[Authorize]
public class TransactionsController : Controller
{
    private readonly ISearchTransactionsUseCase _searchTransactionsUseCase;

    public TransactionsController(ISearchTransactionsUseCase searchTransactionsUseCase)
    {
        _searchTransactionsUseCase = searchTransactionsUseCase;
    }


    public IActionResult Index()
    {
        TransactionsViewModel transactionsViewModel = new TransactionsViewModel();
        return View(transactionsViewModel);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Search(TransactionsViewModel transactionsViewModel)
    {
        var transactions = _searchTransactionsUseCase.Execute(
                 transactionsViewModel.CashierName ?? string.Empty,
                 transactionsViewModel.StartDate,
                 transactionsViewModel.EndDate);

        transactionsViewModel.Transactions = transactions;

        return View("Index", transactionsViewModel);
    }
}
