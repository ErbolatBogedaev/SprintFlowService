namespace SprintFlowService.Domain.Entities;

public sealed class FeatureRequestTask : BaseTask
{
    public int EstimatedHours { get; private set; }

    public FeatureRequestTask(string title, int estimatedHours) : base(title)
    {
        if (estimatedHours < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(estimatedHours), "Estimated hours cannot be negative.");
        }

        EstimatedHours = estimatedHours;
    }
}
