using System.Collections.Generic;
using System.Transactions;
using WHMsystem.Models;
using WHMsystemDAL;

namespace WHMsystemBLL
{
    public class StockTransactionService
    {
        private readonly StockTransactionRepository _stockTransactionRepo;
        private readonly InventoryService _inventoryService;
        private readonly ActivityLogService _activityLogService;

        public StockTransactionService(InventoryService inventoryService, ActivityLogService activityLogService)
        {
            _stockTransactionRepo = new StockTransactionRepository();
            _inventoryService = inventoryService;
            _activityLogService = activityLogService;
        }
        private bool _CheckQuantity(int quantityInStock, int outQuantity)
        {
            return quantityInStock >= outQuantity;
        }
        private bool _GetNewQuantityIfPossible(StockTransaction.enTransactionType transType, int quantityInStock, int transQuantity, ref int newQuantity)
        {
            bool result = false;

            switch (transType)
            {
                case StockTransaction.enTransactionType.IN:
                    {
                        if (true) // TODO : CHANGE IT LATER TO AN IN CONSTRAINT
                        {
                            newQuantity = quantityInStock + transQuantity;
                            result = true;
                        }
                        else
                        {
                            newQuantity = -1;
                            //or throw new exception
                        }
                        break;
                    }
                case StockTransaction.enTransactionType.OUT:
                    {
                        if (_CheckQuantity(quantityInStock, transQuantity))
                        {
                            newQuantity = quantityInStock - transQuantity;
                            result = true;
                        }
                        else
                        {
                            newQuantity = -1;
                            //or throw new exception
                        }
                        break;
                    }
            }
            return result;
        }
        private bool GenerateTransactionLog(int transactionId)
        {
            ActivityLog log = new ActivityLog()
            {
                UserId = UserSession.UserId,
                Action = ActivityLog.enActivityAction.Add,
                TableName = "stock_transactions",
                RecordId = transactionId,
            };
            return _activityLogService.AddNewLog(log);
        }
        public List<StockTransaction> GetAllTransactions()
        {
            return _stockTransactionRepo.GetAllTransactions();
        }
        public StockTransaction FindTransactionById(int transactionId)
        {
            return _stockTransactionRepo.GetTransactionById(transactionId);
        }
        public List<StockTransaction> GetTransactionsByItem(int itemId)
        {
            return _stockTransactionRepo.GetTransactionsByItem(itemId);
        }
        public List<StockTransaction> GetTransactionsBySection(int sectionId)
        {
            return _stockTransactionRepo.GetTransactionsBySection(sectionId);
        }
        public List<StockTransaction> GetTransactionsByItemInSection(int itemId, int sectionId)
        {
            return _stockTransactionRepo.GetTransactionsByItemInSection(itemId, sectionId);
        }
        public bool AddNewTransaction(StockTransaction transaction, bool GenerateLogsForUpdating = false)
        {
            using (TransactionScope scope = new TransactionScope())
            {
                int quantityInStock = _inventoryService.GetItemQuantityInSection(transaction.ItemId, transaction.SectionId);

                int newQuantity = 0;

                if (!_GetNewQuantityIfPossible(transaction.Type, quantityInStock, transaction.Quantity, ref newQuantity))
                    return false;
                if (!_inventoryService.UpdateQuantity(transaction.ItemId, transaction.SectionId, newQuantity))
                    return false;
                if (!_stockTransactionRepo.AddNewTransaction(transaction))
                    return false;
                if (!GenerateTransactionLog(transaction.TransactionId))
                    return false;

                scope.Complete();
                return true;
            }
        }
        public bool DeleteTransaction(int id)
        {
            return _stockTransactionRepo.DeleteTransaction(id);
        }
        public bool UpdateTransaction(StockTransaction transaction)
        {
            return _stockTransactionRepo.UpdateTransaction(transaction);
        }
    }
}