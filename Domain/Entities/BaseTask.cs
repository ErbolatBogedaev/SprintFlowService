namespace SprintFlowService.Domain.Entities;

public abstract class BaseTask
{
    public delegate void TaskCompletedHandler(BaseTask completedTask);

    public event TaskCompletedHandler? OnTaskCompleted;

    public Guid Id { get; init; }
    public string Title { get; protected set; }
    public DateTime CreatedAt { get; init; }
    public bool IsCompleted { get; private set; }

    protected BaseTask(string title)
    {
        Id = Guid.NewGuid();
        Title = title;
        CreatedAt = DateTime.UtcNow;
        IsCompleted = false;
    }

    public void CompleteTask()
    {
        if (IsCompleted)
        {
            return;
        }

        IsCompleted = true;
        OnTaskCompleted?.Invoke(this);
    }
}
