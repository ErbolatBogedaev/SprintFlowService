using Microsoft.AspNetCore.Mvc;
using SprintFlowService.Application.Services;
using SprintFlowService.Contracts.Requests;
using SprintFlowService.Contracts.Responses;
using SprintFlowService.Domain.Entities;
using SprintFlowService.Infrastructure.Repositories;

namespace SprintFlowService.Api.Controllers;

[ApiController]
[Route("api/tasks")]
[Produces("application/json")]
public sealed class TasksController : ControllerBase
{
    private readonly ITaskRepository _repository;

    public TasksController(ITaskRepository repository)
    {
        _repository = repository;
    }

    /// <summary>
    /// Returns all tasks stored in memory.
    /// </summary>
    [HttpGet]
    [ProducesResponseType(typeof(TaskEnvelope<IReadOnlyCollection<BaseTask>>), StatusCodes.Status200OK)]
    public ActionResult<TaskEnvelope<IReadOnlyCollection<BaseTask>>> GetAllTasks()
    {
        var tasks = _repository.GetAll();
        return Ok(new TaskEnvelope<IReadOnlyCollection<BaseTask>>("Tasks loaded successfully.", tasks));
    }

    /// <summary>
    /// Returns filtered task analytics using LINQ.
    /// </summary>
    [HttpGet("summary")]
    [ProducesResponseType(typeof(TaskEnvelope<TaskSummaryResponse>), StatusCodes.Status200OK)]
    public ActionResult<TaskEnvelope<TaskSummaryResponse>> GetSummary()
    {
        var summary = TaskFilterService.BuildSummary(_repository.GetAll());
        return Ok(new TaskEnvelope<TaskSummaryResponse>("Task summary generated.", summary));
    }

    /// <summary>
    /// Creates a new bug report task.
    /// </summary>
    [HttpPost("bug")]
    [ProducesResponseType(typeof(TaskEnvelope<BugReportTask>), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public ActionResult<TaskEnvelope<BugReportTask>> CreateBug([FromBody] CreateBugTicketRequest request)
    {
        var bugTask = new BugReportTask(request.Title.Trim(), request.SeverityLevel);
        _repository.AddBug(bugTask);

        return CreatedAtAction(
            nameof(GetAllTasks),
            new { id = bugTask.Id },
            new TaskEnvelope<BugReportTask>("Bug report created.", bugTask));
    }

    /// <summary>
    /// Creates a new feature request task.
    /// </summary>
    [HttpPost("feature")]
    [ProducesResponseType(typeof(TaskEnvelope<FeatureRequestTask>), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public ActionResult<TaskEnvelope<FeatureRequestTask>> CreateFeature([FromBody] CreateFeatureTicketRequest request)
    {
        var featureTask = new FeatureRequestTask(request.Title.Trim(), request.EstimatedHours);
        _repository.AddFeature(featureTask);

        return CreatedAtAction(
            nameof(GetAllTasks),
            new { id = featureTask.Id },
            new TaskEnvelope<FeatureRequestTask>("Feature request created.", featureTask));
    }

    /// <summary>
    /// Marks a task as completed and triggers the completion event.
    /// </summary>
    [HttpPut("{id:guid}/complete")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public IActionResult CompleteTask(Guid id)
    {
        var success = _repository.Complete(id);
        if (!success)
        {
            return NotFound(new { message = $"Task with id '{id}' was not found." });
        }

        return NoContent();
    }
}
