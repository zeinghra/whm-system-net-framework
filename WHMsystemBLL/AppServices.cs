namespace WHMsystemBLL
{
    public static class AppServices
    {
        // independent service
        public static ActivityLogService ActivityLogService = new ActivityLogService();
        public static AlertService AlertService = new AlertService();
        public static WorkerService WorkerService = new WorkerService();
        public static CustomerService CustomerService = new CustomerService();
        public static SupplierService SupplierService = new SupplierService();
        public static CategoryService CategoryService = new CategoryService();
        public static TaskService TaskService = new TaskService();
        public static RoleService RoleService = new RoleService();
        public static SectionService SectionService = new SectionService();
        // dependent services
        public static InventoryService InventoryService = new InventoryService(ActivityLogService);
        public static ItemService ItemService = new ItemService(CategoryService, SupplierService, InventoryService);
        public static StockTransactionService StockTransactionService = new StockTransactionService(InventoryService, ActivityLogService);
        public static OrderService OrderService = new OrderService(StockTransactionService, InventoryService, ActivityLogService, WorkerService, TaskService);
        public static DamagedItemService DamagedItemService = new DamagedItemService(StockTransactionService, ActivityLogService);
        public static UserService UserService = new UserService(ActivityLogService);
    }
}
