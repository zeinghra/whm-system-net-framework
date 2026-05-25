using System;
using System.Collections.Generic;
using System.Transactions;
using WHMsystem.Models;
using WHMsystemDAL;

namespace WHMsystemBLL
{
    public class DamagedItemService
    {
        private readonly DamagedItemRepository _damageRepo = new DamagedItemRepository();
        private readonly StockTransactionService _stockTransactionService;
        private readonly ActivityLogService _activityLogService;

        public DamagedItemService(StockTransactionService stockTransactionService, ActivityLogService activityLogService)
        {
            _stockTransactionService = stockTransactionService;
            _activityLogService = activityLogService;
        }

        private bool _GenerateAddDamageLog(int damagedItemID)
        {
            ActivityLog activityLog = new ActivityLog()
            {
                UserId = UserSession.UserId,
                Action = ActivityLog.enActivityAction.Add,
                TableName = "damaged_items",
                RecordId = damagedItemID,
                Details = "Added DamagedItems and Updated Quantity"
            };
            return _activityLogService.AddNewLog(activityLog);
        }
        private bool _GenerateTransaction(DamagedItem damage)
        {

            StockTransaction transaction = new StockTransaction()
            {
                ItemId = damage.ItemId,
                SectionId = damage.SectionId,
                UserId = damage.ReportedBy,
                Type = StockTransaction.enTransactionType.OUT,
                Quantity = damage.Quantity,
                ReferenceType = StockTransaction.enReferenceType.Damage,
                ReferenceId = damage.DamagedId,
            };
            bool transactionAdded = _stockTransactionService.AddNewTransaction(transaction, false);

            if (!transactionAdded)
            {
                return false;
            }
            else return true;
        }

        public List<DamagedItem> GetAllDamageItems()
        {
            return _damageRepo.GetAllDamageItems();
        }

        public bool AddDamageItem(DamagedItem damage)
        {
            using (TransactionScope scope = new TransactionScope())
            {
                if (damage == null)
                    throw new ArgumentNullException(nameof(damage));

                bool DamageAdded = _damageRepo.AddDamageItem(damage);

                if (!DamageAdded) return false;

                if (!_GenerateTransaction(damage)) // fast fail
                    return false;

                if (!_GenerateAddDamageLog(damage.DamagedId)) // fast fail
                    return false;
                scope.Complete();
                return true;
            }
        }

        public bool DeleteDamageItem(int damageItemId)
        {
            return _damageRepo.DeleteDamageItem(damageItemId);
        }
        public bool UpdateDamageItem(DamagedItem damage)
        {
            return _damageRepo.UpdateDamageItem(damage);
        }
    }
}
