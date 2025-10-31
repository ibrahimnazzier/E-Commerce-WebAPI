using E_Commerce.Models;

namespace E_Commerce.Interfaces
{
    public enum UpdateResult
    {
        Success,
        NotFound,
        ValidationError
    }
    public interface ICategoryService
    {

        IEnumerable<Category>? GetAllCategories();
        Category? GetCategoryById(int id);
        void CreateCategory(Category category);
        public UpdateResult UpdateCategory(int id, Category category);
        public UpdateResult DeleteCategory(int id);

    }
}
