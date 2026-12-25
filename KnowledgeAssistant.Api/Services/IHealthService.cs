namespace KnowledgeAssistant.Api.Services
{
    public interface IHealthService
    {
        HealthStatusResponse GetStatus();
    }
    public record HealthStatusResponse(
    string Status,
    string Application,
    string Environment,
    DateTimeOffset Timestamp);
}
