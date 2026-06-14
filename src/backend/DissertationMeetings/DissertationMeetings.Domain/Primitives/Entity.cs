namespace DissertationMeetings.Domain.Primitives;

public abstract class Entity
{
    public Guid Id { get; protected set; } = Guid.CreateVersion7();
    public DateTime CreatedOnUtc { get; protected set; } = DateTime.UtcNow;
    public bool Irrelevant { get; protected set; } = false;

    public void ToggleIrrelevantFlag()
    {
        Irrelevant = !Irrelevant;
    }
}
