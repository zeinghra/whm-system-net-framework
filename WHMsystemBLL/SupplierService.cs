using System.Collections.Generic;
using WHMsystem.Models;
using WHMsystemDAL;

namespace WHMsystemBLL
{
    public class SupplierService
    {
        private SupplierRepository _suppliersRepo;

        public SupplierService() { _suppliersRepo = new SupplierRepository(); }

        public Supplier GetSupplierById(int id)
        {
            return _suppliersRepo.GetSupplierById(id);
        }
        public bool AddNewSupplier(Supplier Supplier)
        {
            return _suppliersRepo.AddNewSupplier(Supplier);
        }
        public bool DeleteSupplierById(int id)
        {
            return _suppliersRepo.DeleteSupplier(id);
        }

        public bool UpdateSupplier(Supplier Supplier)
        {
            return _suppliersRepo.UpdateSupplier(Supplier);
        }

        public List<Supplier> GetAllSuppliers()
        {
            return _suppliersRepo.GetAllSuppliers();
        }
    }
}
