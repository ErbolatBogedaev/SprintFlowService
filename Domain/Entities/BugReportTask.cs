using SprintFlowService.Domain.Enums;

namespace SprintFlowService.Domain.Entities;

public sealed class BugReportTask : BaseTask
{
    public BugSeverity SeverityLevel { get; private set; }

    public BugReportTask(string title, BugSeverity severityLevel) : base(title)
    {
        SeverityLevel = severityLevel;
    }
}
