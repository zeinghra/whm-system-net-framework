using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;
using WHMsystem.Models;
using WHMsystemDAL;


namespace WHMsystemBLL
{
    public class StockTransactionService
    {
        private readonly StockTransactionRepository _stockTransactionRepo;

        bool CheckQuantity(int quantityInStock,int outQuantity)
        {
            return quantityInStock>=outQuantity;
        }
 
        bool NewQuantity(StockTransaction.enTransactionType transType,int quantityInStock,int transQuantity,ref int newQuantity)
        {
            bool result = false;

            switch (transType)
            {
                case StockTransaction.enTransactionType.IN:
                    {
                        if (CheckQuantity(quantityInStock, transQuantity))
                        {
                            newQuantity = quantityInStock + transQuantity;
                            result= true;       
                        }
                        else
                        {
                            newQuantity = -1;  
                        }
                        break;
                    }
                case StockTransaction.enTransactionType.OUT:
                    {
                        if (CheckQuantity(quantityInStock, transQuantity))
                        {
                            newQuantity = quantityInStock - transQuantity;
                            result= true;
                        }
                        else
                        {
                            newQuantity = -1;
                        }
                        break;
                    }
            }
            return result;
        }

        public bool AddNewTransaction(StockTransaction transaction)
        {
            int quantityInStock = InventoryService.GetItemQuantityInSection(transaction.ItemId, transaction.SectionId);
            int newQuantity = 0;

            if (NewQuantity(transaction.Type, quantityInStock, transaction.Quantity, ref newQuantity))
            {
                if (InventoryService.UpdateQuantity(transaction.ItemId, transaction.SectionId, newQuantity))
                {
                    return _stockTransactionRepo.AddNewTransaction(transaction);
                }
                else return false;
            }
            else return false;    
        }
    }
}
