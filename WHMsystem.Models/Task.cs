namespace WHMsystem.Models
{
    public class Task
    {
        public enum enTaskStatus { Pending = 0, Done = 1 }
        public int TaskId { get; set; }
        public int WorkerId { get; set; }
        public int OrderId { get; set; }
        public int ItemId { get; set; }
        public int SectionId { get; set; }
        public int QuantityToPick { get; set; }
        public enTaskStatus Status { get; set; }
    }
}
