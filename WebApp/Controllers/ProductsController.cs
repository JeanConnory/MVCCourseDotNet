using CoreBusiness;
using Microsoft.AspNetCore.Mvc;
using UseCases.CategoriesUseCases.Interfaces;
using UseCases.ProductsUseCases.Interfaces;
using WebApp.ViewModels;

namespace WebApp.Controllers
{
    public class ProductsController : Controller
    {
        private readonly IAddProductUseCase _addProductUseCase;
        private readonly IEditProductUseCase _editProductUseCase;
        private readonly IDeleteProductUseCase _deleteProductUseCase;
        private readonly IViewSelectedProductUseCase _viewSelectedProductUseCase;
        private readonly IViewProductsUseCase _viewProductsUseCase;
        private readonly IViewCategoriesUseCase _viewCategoriesUseCase;
        private readonly IViewProductsInCategoryUseCase _viewProductsInCategoryUseCase;

        public ProductsController(IAddProductUseCase addProductUseCase,
            IEditProductUseCase editProductUseCase,
            IDeleteProductUseCase deleteProductUseCase,
            IViewSelectedProductUseCase viewSelectedProductUseCase,
            IViewProductsUseCase viewProductsUseCase,
            IViewCategoriesUseCase viewCategoriesUseCase,
            IViewProductsInCategoryUseCase viewProductsInCategoryUseCase
            )
        {
            _addProductUseCase = addProductUseCase;
            _editProductUseCase = editProductUseCase;
            _deleteProductUseCase = deleteProductUseCase;
            _viewSelectedProductUseCase = viewSelectedProductUseCase;
            _viewProductsUseCase = viewProductsUseCase;
            _viewCategoriesUseCase = viewCategoriesUseCase;
            _viewProductsInCategoryUseCase = viewProductsInCategoryUseCase;
        }

        public IActionResult Index()
        {
            var products = _viewProductsUseCase.Execute(loadCategory: true);
            return View(products);
        }

        public IActionResult Add()
        {
            ViewBag.Action = "add";

            var productViewModel = new ProductViewModel
            {
                Categories = _viewCategoriesUseCase.Execute()
            };

            return View(productViewModel);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Add(ProductViewModel productViewModel)
        {
            if (ModelState.IsValid)
            {
                _addProductUseCase.Execute(productViewModel.Product);
                return RedirectToAction(nameof(Index));
            }

            ViewBag.Action = "add";

            productViewModel.Categories = _viewCategoriesUseCase.Execute();

            return View(productViewModel);
        }

        public IActionResult Edit(int id)
        {
            ViewBag.Action = "edit";

            var productViewModel = new ProductViewModel
            {
                Product = _viewSelectedProductUseCase.Execute(id) ?? new Product(),
                Categories = _viewCategoriesUseCase.Execute()
            };

            return View(productViewModel);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(ProductViewModel productViewModel)
        {
            if (ModelState.IsValid)
            {
                _editProductUseCase.Execute(productViewModel.Product.ProductId, productViewModel.Product);
                return RedirectToAction(nameof(Index));
            }

            ViewBag.Action = "edit";

            productViewModel.Categories = _viewCategoriesUseCase.Execute();
            return View(productViewModel);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Delete(int id)
        {
            _deleteProductUseCase.Execute(id);
            return RedirectToAction(nameof(Index));
        }

        public IActionResult ProductsByCategoryPartial(int categoryId)
        {
            var products = _viewProductsInCategoryUseCase.Execute(categoryId);
            return PartialView("_Products", products);
        }
    }
}
