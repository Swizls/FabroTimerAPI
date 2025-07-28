namespace FabroTimerAPI
{
    public record CreateTaskRequest(int Id,string Description, DateTime TaskStartedAt, DateTime TaskEndedAt);
}