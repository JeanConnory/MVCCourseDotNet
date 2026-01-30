using CoreBusiness;

namespace UseCases.CategoriesUseCases.Interfaces
{
    public interface IEditCategoryUseCase
    {
        void Execute(int categoryId, Category category);
    }
}