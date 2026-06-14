namespace DissertationMeetings.Domain.Primitives;

public abstract class Job : Entity
{
    public JobStatus Status { get; protected set; } = JobStatus.InProcess;
    public string? ErrorMessage { get; protected set; }

    public void ChangeStatus(JobStatus status)
    {
        Status = status;
    }

    public void ProvideError(string errorMessage)
    {
        ErrorMessage = errorMessage;
        Status = JobStatus.Error;
    }

    public void Retry()
    {
        ErrorMessage = null;
        Status = JobStatus.InProcess;
    }
}
