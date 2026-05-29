using System.Collections.Generic;
using System.Linq;
using WHMsystem.Models;
using WHMsystemDAL;


namespace WHMsystemBLL
{
    public class ItemService
    {
        private readonly ItemRepository _itemsRepo;
        private readonly CategoryService _categoryService;
        private readonly SupplierService _supplierService;

        public ItemService(CategoryService categoryService, SupplierService supplierService)
        {
            _itemsRepo = new ItemRepository();
            _categoryService = categoryService;
            _supplierService = supplierService;
        }

        public List<Item> GetAllItems()
        {
            return _itemsRepo.GetAllItems();
        }

        // Get a Items by its id
        public Item GetItemById(int id)
        {
            return _itemsRepo.GetItemById(id);
        }

        // Create a new Items
        public bool AddNewItem(Item Items)
        {
            return _itemsRepo.AddNewItem(Items);
        }

        // Update an existing Items
        public bool UpdateItem(Item Items)
        {
            return _itemsRepo.UpdateItem(Items);
        }

        // Delete a Items by id
        public bool DeleteItem(int id)
        {
            return _itemsRepo.DeleteItem(id);
        }

        // Inside ItemService.cs
        public List<ItemViewModel> GetAllItemsWithCategoryNamesAndSuppliers()
        {
            List<Item> items = _itemsRepo.GetAllItems().Where(i => i.IsActive == true).ToList();
            List<Category> categories = _categoryService.GetCategories();
            List<Supplier> suppliers = _supplierService.GetAllSuppliers();

            // Perform the join in memory (fast and clean)
            return items.Select(i =>
            {
                var category = categories.FirstOrDefault(c => c.CategoryId == i.CategoryId);
                var supplier = suppliers.FirstOrDefault(s => s.SupplierId == i.SupplierId);


                return new ItemViewModel
                {
                    ItemId = i.ItemId,
                    Name = i.Name,
                    Description = i.Description,
                    Unit = i.Unit,
                    Category = category?.CategoryName ?? "N/A",
                    Supplier = supplier != null ? supplier.FullName : "N/A",
                    ReorderLevel = i.ReorderLevel
                };
            })
            .ToList();
        }
    }
}
