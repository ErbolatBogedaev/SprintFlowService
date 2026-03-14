namespace SprintFlowService.Contracts.Responses;

public sealed record TaskEnvelope<T>(string Message, T Data);
