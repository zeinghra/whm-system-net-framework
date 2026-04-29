using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WHMsystemDAL;
using WHMsystem.Models;
using System.Linq.Expressions;

namespace WHMsystemBLL
{
    public class DamagedItemService
    {
        DamagedItemRepository _damageRepo;
        StockTransactionService _stockTransaction;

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
            bool transactionAdded = _stockTransaction.AddNewTransaction(transaction);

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
            if (damage == null)
                throw new ArgumentNullException(nameof(damage));

            bool DamageAdded = _damageRepo.AddDamageItem(damage);

            if (!DamageAdded) return false;

            if (!_GenerateTransaction(damage))
            {
                DeleteDamageItem(damage.DamagedId);
                return false;
            }

            return true;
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
