using SprintFlowService.Domain.Entities;
using SprintFlowService.Domain.Enums;

namespace SprintFlowService.Infrastructure.Repositories;

public sealed class InMemoryTaskRepository : ITaskRepository
{
    private readonly ILogger<InMemoryTaskRepository> _logger;

    private readonly List<BaseTask> _tasks =
    [
        new BugReportTask("Checkout page freezes after coupon apply", BugSeverity.Critical),
        new BugReportTask("Sidebar overlaps content on 1366px screens", BugSeverity.High),
        new BugReportTask("Typo in onboarding tooltip", BugSeverity.Low),
        new FeatureRequestTask("Add sprint archive page", 10),
        new FeatureRequestTask("Support task labels and colors", 14)
    ];

    public InMemoryTaskRepository(ILogger<InMemoryTaskRepository> logger)
    {
        _logger = logger;

        foreach (var task in _tasks)
        {
            Subscribe(task);
        }
    }

    public IReadOnlyCollection<BaseTask> GetAll() => _tasks.AsReadOnly();

    public BaseTask? GetById(Guid id) => _tasks.FirstOrDefault(task => task.Id == id);

    public BugReportTask AddBug(BugReportTask bugTask)
    {
        Subscribe(bugTask);
        _tasks.Add(bugTask);
        return bugTask;
    }

    public FeatureRequestTask AddFeature(FeatureRequestTask featureTask)
    {
        Subscribe(featureTask);
        _tasks.Add(featureTask);
        return featureTask;
    }

    public bool Complete(Guid id)
    {
        var task = GetById(id);
        if (task is null)
        {
            return false;
        }

        task.CompleteTask();
        return true;
    }

    private void Subscribe(BaseTask task)
    {
        task.OnTaskCompleted += HandleTaskCompleted;
    }

    private void HandleTaskCompleted(BaseTask completedTask)
    {
        _logger.LogInformation(
            "SprintFlow event -> task completed: {TaskId} | {TaskTitle} | {TaskType}",
            completedTask.Id,
            completedTask.Title,
            completedTask.GetType().Name);
    }
}
