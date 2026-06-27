namespace WHMsystem.Models.ViewModels
{
    public class CartItemViewModel
    {
        public int ItemId { get; set; }
        public string ItemName { get; set; }
        public string ItemDescription { get; set; }
        public string SupplierName { get; set; }
        public int QuantityInStock { get; set; }
    }
}
