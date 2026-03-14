using SprintFlowService.Domain.Entities;

namespace SprintFlowService.Contracts.Responses;

public sealed record TaskSummaryResponse(
    IReadOnlyCollection<BugReportTask> HighSeverityIncompleteBugReports,
    int TotalEstimatedHoursForIncompleteFeatures,
    int TotalOpenTasks,
    int TotalCompletedTasks);
