


namespace WHMsystem.Models
{
    public class Item
    {
        public int ItemId { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public string Unit {  get; set; }
        public int CategoryId { get; set; }
        public int SupplierId { get; set; }
        public int ReorderLevel { get; set; }
        public bool IsActive { get; set; }
    }
}
