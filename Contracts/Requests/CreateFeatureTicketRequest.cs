using System.ComponentModel.DataAnnotations;

namespace SprintFlowService.Contracts.Requests;

public sealed record CreateFeatureTicketRequest(
    [property: Required, MinLength(3)] string Title,
    [property: Range(0, 500)] int EstimatedHours);
