using SprintFlowService.Domain.Entities;

namespace SprintFlowService.Infrastructure.Repositories;

public interface ITaskRepository
{
    IReadOnlyCollection<BaseTask> GetAll();
    BaseTask? GetById(Guid id);
    BugReportTask AddBug(BugReportTask bugTask);
    FeatureRequestTask AddFeature(FeatureRequestTask featureTask);
    bool Complete(Guid id);
}
