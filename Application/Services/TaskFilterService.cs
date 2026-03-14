using SprintFlowService.Contracts.Responses;
using SprintFlowService.Domain.Entities;
using SprintFlowService.Domain.Enums;

namespace SprintFlowService.Application.Services;

public static class TaskFilterService
{
    public static TaskSummaryResponse BuildSummary(IEnumerable<BaseTask> tasks)
    {
        var taskList = tasks.ToList();

        var highSeverityIncompleteBugReports = taskList
            .OfType<BugReportTask>()
            .Where(task => !task.IsCompleted && task.SeverityLevel >= BugSeverity.High)
            .OrderByDescending(task => task.CreatedAt)
            .ToList();

        var totalEstimatedHoursForIncompleteFeatures = taskList
            .OfType<FeatureRequestTask>()
            .Where(task => !task.IsCompleted)
            .Sum(task => task.EstimatedHours);

        var totalOpenTasks = taskList.Count(task => !task.IsCompleted);
        var totalCompletedTasks = taskList.Count(task => task.IsCompleted);

        return new TaskSummaryResponse(
            highSeverityIncompleteBugReports,
            totalEstimatedHoursForIncompleteFeatures,
            totalOpenTasks,
            totalCompletedTasks);
    }
}
