using System.Collections.Generic;
using WHMsystem.Models;
using WHMsystemDAL;


namespace WHMsystemBLL
{
    public class CategoryService
    {
        private CategoryRepository _categoryRepo;

        public CategoryService()
        {
            _categoryRepo = new CategoryRepository();
        }

        public Category GetCategoryById(int id)
        {
            return _categoryRepo.GetCategoryById(id);
        }

        public List<Category> GetCategories()
        {
            return _categoryRepo.GetAllCategories();
        }

        public bool AddNewCategory(Category category)
        {
            return _categoryRepo.AddNewCategory(category);
        }
        public bool DeleteCategory(int id)
        {
            return _categoryRepo.DeleteCategory(id);
        }

        public bool UpdateCategory(Category category)
        {
            return _categoryRepo.UpdateCategory(category);
        }
    }
}
