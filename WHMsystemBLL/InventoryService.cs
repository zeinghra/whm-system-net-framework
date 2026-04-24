using System.Collections.Generic;
using System.Runtime.InteropServices;
using WHMsystem.Models;
using WHMsystemDAL;

namespace WHMsystemBLL
{
    
    
    public class InventoryService
    {
        private readonly InventoryRepository _inventoryRepo = new InventoryRepository();

        public List<Inventory> GetAllItemsInAllSections()
        {
            return _inventoryRepo.GetAllItemsInAllSections();
        }
        public List<Inventory> GetItemInAllSections(int itemId)
        {
            return _inventoryRepo.GetItemInAllSections(itemId);
        }
        public List<Inventory> GetAllItemsinSection(int sectionId)
        {
            return _inventoryRepo.GetAllItemsinSection(sectionId);
        }
        public Inventory GetIteminSection(int itemId, int sectionId)
        {
            return _inventoryRepo.GetIteminSection(itemId, sectionId);
        }
        public static int GetItemQuantityInSection(int ItemId, int SectionId)
        {
            return InventoryRepository.GetItemQuantityInSection(ItemId, SectionId);
        }
        public int GetTotalQuantity(int itemId)
        {
            return _inventoryRepo.GetTotalQuantity(itemId);
        }
        public static bool IsInventoryExists(int itemId, int sectionId)
        {
            return InventoryRepository.IsInventoryExists(itemId, sectionId);
        }
        public static bool UpdateQuantity(int ItemId,int SectionId,int Quantity)
        {
            if(!IsInventoryExists(ItemId, SectionId))
            {
                return InventoryRepository.AddIfNotExists(ItemId, SectionId, Quantity);
            }
            else
                return InventoryRepository.UpdateQuantity(ItemId, SectionId, Quantity);
        }
    }
}
