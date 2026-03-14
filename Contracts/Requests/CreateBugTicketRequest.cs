using System.ComponentModel.DataAnnotations;
using SprintFlowService.Domain.Enums;

namespace SprintFlowService.Contracts.Requests;

public sealed record CreateBugTicketRequest(
    [property: Required, MinLength(3)] string Title,
    BugSeverity SeverityLevel);
