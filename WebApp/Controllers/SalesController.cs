using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using UseCases.CategoriesUseCases.Interfaces;
using UseCases.ProductsUseCases.Interfaces;
using WebApp.ViewModels;


namespace WebApp.Controllers;

[Authorize(Policy = "Cashiers")]
public class SalesController : Controller
{
    private readonly IViewCategoriesUseCase _viewCategoriesUseCase;
    private readonly IViewSelectedProductUseCase _viewSelectedProductUseCase;
    private readonly ISellProductUseCase _sellProductUseCase;
    private readonly IViewProductsInCategoryUseCase _viewProductsInCategoryUseCase;

    public SalesController(IViewCategoriesUseCase viewCategoriesUseCase,
        IViewSelectedProductUseCase viewSelectedProductUseCase,
        ISellProductUseCase sellProductUseCase,
        IViewProductsInCategoryUseCase viewProductsInCategoryUseCase)
    {
        _viewCategoriesUseCase = viewCategoriesUseCase;
        _viewSelectedProductUseCase = viewSelectedProductUseCase;
        _sellProductUseCase = sellProductUseCase;
        _viewProductsInCategoryUseCase = viewProductsInCategoryUseCase;
    }

    public IActionResult Index()
    {
        var salesViewModel = new SalesViewModel
        {
            Categories = _viewCategoriesUseCase.Execute()
        };

        return View(salesViewModel);
    }

    public IActionResult SellProductPartial(int productId)
    {
        var product = _viewSelectedProductUseCase.Execute(productId);
        return PartialView("_SellProduct", product);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Sell(SalesViewModel salesViewModel)
    {
        if (ModelState.IsValid)
        {
            // Sell the product
            _sellProductUseCase.Execute(
                "cashier1",
                salesViewModel.SelectedProductId,
                salesViewModel.QuantityToSell);
        }
        var product = _viewSelectedProductUseCase.Execute(salesViewModel.SelectedProductId);
        salesViewModel.SelectedCategoryId = (product?.CategoryId == null) ? 0 : product.CategoryId.Value;
        salesViewModel.Categories = _viewCategoriesUseCase.Execute();

        return View("Index", salesViewModel);
    }

    public IActionResult ProductsByCategoryPartial(int categoryId)
    {
        var products = _viewProductsInCategoryUseCase.Execute(categoryId);
        return PartialView("_Products", products);
    }

    //[HttpPost]
    //[ValidateAntiForgeryToken]
    //public IActionResult Sell(SalesViewModel salesViewModel)
    //{
    //    if (ModelState.IsValid)
    //    {
    //        var prod = ProductsRepository.GetProductById(salesViewModel.SelectedProductId);
    //        if (prod != null)
    //        {
    //            TransactionsRepository.Add("Cashier1", salesViewModel.SelectedProductId, prod.Name, prod.Price.HasValue ? prod.Price.Value : 0,
    //                prod.Quantity.HasValue ? prod.Quantity.Value : 0, salesViewModel.QuantityToSell);

    //            prod.Quantity -= salesViewModel.QuantityToSell;
    //            ProductsRepository.UpdateProduct(salesViewModel.SelectedProductId, prod);
    //        }
    //    }
    //    var product = ProductsRepository.GetProductById(salesViewModel.SelectedProductId);
    //    salesViewModel.SelectedCategoryId = (product?.CategoryId == null) ? 0 : product.CategoryId.Value;
    //    salesViewModel.Categories = CategoriesRepository.GetCategories();

    //    return View("Index", salesViewModel);
    //}
}
