using CoreBusiness;
using Microsoft.AspNetCore.Mvc;
using UseCases.CategoriesUseCases.Interfaces;

namespace WebApp.Controllers
{
    public class CategoriesController : Controller
    {
        private readonly IViewCategoriesUseCase _viewCategoriesUseCase;
        private readonly IViewSelectedCategoryUseCase _viewSelectedCategoryUseCase;
        private readonly IAddCategoryUseCase _addCategoryUseCase;
        private readonly IEditCategoryUseCase _editCategoryUseCase;
        private readonly IDeleteCategoryUseCase _deleteCategoryUseCase;

        public CategoriesController(IViewCategoriesUseCase viewCategoriesUseCase, IViewSelectedCategoryUseCase viewSelectedCategoryUseCase,
            IAddCategoryUseCase addCategoryUseCase, IEditCategoryUseCase editCategoryUseCase, IDeleteCategoryUseCase deleteCategoryUseCase)
        {
            _viewCategoriesUseCase = viewCategoriesUseCase;
            _viewSelectedCategoryUseCase = viewSelectedCategoryUseCase;
            _addCategoryUseCase = addCategoryUseCase;
            _editCategoryUseCase = editCategoryUseCase;
            _deleteCategoryUseCase = deleteCategoryUseCase;
        }

        public IActionResult Index()
        {
            var categories = _viewCategoriesUseCase.Execute();
            return View(categories);
        }

        public IActionResult Add()
        {
            ViewBag.Action = "add";

            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Add(Category category)
        {
            if (ModelState.IsValid)
            {
                _addCategoryUseCase.Execute(category);
                return RedirectToAction(nameof(Index));
            }

            ViewBag.Action = "add";

            return View(category);
        }

        public IActionResult Edit(int? id)
        {
            ViewBag.Action = "edit";

            var category = _viewSelectedCategoryUseCase.Execute(id.HasValue ? id.Value : 0);

            return View(category);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(Category category)
        {
            if (ModelState.IsValid)
            {
                _editCategoryUseCase.Execute(category.CategoryId, category);
                return RedirectToAction(nameof(Index));
            }

            ViewBag.Action = "edit";

            return View(category);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Delete(int categoryId)
        {
            _deleteCategoryUseCase.Execute(categoryId);
            return RedirectToAction(nameof(Index));
        }
    }
}
