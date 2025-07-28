namespace FabroTimerAPI
{
    public class Task
    {
        public int Id { get; init; }
        public string? Description { get; init; }
        public DateTime TaskStartTime { get; init; }

        public DateTime TaskEndTime { get; init; }

    }
}