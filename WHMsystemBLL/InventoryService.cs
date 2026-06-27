using System.Collections.Generic;
using WHMsystem.Models;
using WHMsystem.Models.ViewModels;
using WHMsystemDAL;

namespace WHMsystemBLL
{
    public class InventoryService
    {
        private readonly InventoryRepository _inventoryRepo = new InventoryRepository();
        private readonly ActivityLogService _activityLogService;

        public InventoryService(ActivityLogService activityLogService)
        {
            _activityLogService = activityLogService;
        }

        private bool _GenerateUpdateQuantityLog(int ItemId, int SectionId)
        {
            ActivityLog log = new ActivityLog()
            {
                UserId = UserSession.UserId,
                Action = ActivityLog.enActivityAction.Update,
                TableName = "Inventory",
                Details = $"Updated Quantity Of item{ItemId} in section{SectionId}"
            };
            return _activityLogService.AddNewLog(log);
        }
        private bool _GenerateAddQuantityIfNotExistsLog(int ItemId, int SectionId)
        {
            ActivityLog log = new ActivityLog()
            {
                UserId = UserSession.UserId,
                Action = ActivityLog.enActivityAction.Add,
                TableName = "Inventory",
                Details = $"Added New Inventory Of item{ItemId} in section{SectionId}"
            };
            return _activityLogService.AddNewLog(log);
        }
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
        public int GetItemQuantityInSection(int ItemId, int SectionId)
        {
            return InventoryRepository.GetItemQuantityInSection(ItemId, SectionId);
        }
        public int GetTotalQuantity(int itemId)
        {
            return _inventoryRepo.GetTotalQuantity(itemId);
        }
        public bool IsInventoryExists(int itemId, int sectionId)
        {
            return InventoryRepository.IsInventoryExists(itemId, sectionId);
        }
        public bool UpdateQuantity(int ItemId, int SectionId, int Quantity, bool GenerateLogs = false)
        {
            bool UpdatedQuantity = false;
            if (!IsInventoryExists(ItemId, SectionId))
            {
                if (InventoryRepository.AddIfNotExists(ItemId, SectionId, Quantity))
                {

                    if (GenerateLogs)
                    {
                        UpdatedQuantity = _GenerateAddQuantityIfNotExistsLog(ItemId, SectionId);
                    }
                    else
                        UpdatedQuantity = true;
                }
            }
            else
            {
                if (InventoryRepository.UpdateQuantity(ItemId, SectionId, Quantity))
                {
                    if (GenerateLogs)
                    {
                        UpdatedQuantity = _GenerateUpdateQuantityLog(ItemId, SectionId);
                    }
                    else UpdatedQuantity = true;

                }
            }
            return UpdatedQuantity;
        }
        public int GetTotalQuantityOfItemFromInventory(List<Inventory> inventories, int itemId)
        {
            int total = 0;

            inventories.ForEach(i =>
            {
                if (i.ItemId == itemId)
                    total += i.Quantity;
            });

            return total;
        }
        public List<InventoryViewModel> GetAllInventoriesWithItemAndSectionNames()
        {
            return AppServices.InventoryService._inventoryRepo.GetAllInventoriesWithItemAndSectionNames();
        }
        public List<InventoryViewModel> GetAllItemsInSectionWithItemAndSectionNames(int sectionId)
        {
            return AppServices.InventoryService._inventoryRepo.GetAllItemsInSectionWithItemAndSectionNames(sectionId);
        }
    }
}
