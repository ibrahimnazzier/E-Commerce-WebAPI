using E_Commerce.Core;
using E_Commerce.Interfaces;
using E_Commerce.Models;
using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace E_Commerce.Service
{

    public class CategoryService : ICategoryService
    {
        private readonly IUnityOfWork _unityOfWork;

        public CategoryService(IUnityOfWork unityOfWork) {
         _unityOfWork = unityOfWork;
        }
        public void CreateCategory(Category category)
        {
            _unityOfWork.Categories.Add(category);
            _unityOfWork.Save();
         //throw new NotImplementedException();
        }

        public IEnumerable<Category>? GetAllCategories()
        {
            IEnumerable<Category>? categories = _unityOfWork.Categories.GetAll();
            if(categories == null)
                return null;
            return categories;
        }

        public Category? GetCategoryById(int id)
        {
           Category category = _unityOfWork.Categories.GetByID(id);
            if (category == null)
            {
                return null;
            }
            return category;
        }
        public UpdateResult DeleteCategory(int id)
        {
            Category? category = GetCategoryById(id);
            if (category == null)
            {
                return UpdateResult.NotFound;
            }
            try
            {
                _unityOfWork.Categories.Delete(category);
                _unityOfWork.Save();
                return UpdateResult.Success;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
           
        }
        public UpdateResult UpdateCategory(int id ,Category category) { 
           Category? _category = GetCategoryById(id);
            if (_category == null)
            {
                return UpdateResult.NotFound;
            }
            else if (_category.id != category.id)
            {
                return UpdateResult.ValidationError;
            }
            else
            {
                _category.Name = category.Name;
                _category.Description = category.Description;
                _unityOfWork.Save();
                return UpdateResult.Success;
            }

        }

    }
}
