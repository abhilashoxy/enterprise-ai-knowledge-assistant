namespace KnowledgeAssistant.Api.Services
{
    public class HealthService : IHealthService
    {
        public HealthStatusResponse GetStatus()
        {
            return new HealthStatusResponse(
                Status: "Healthy",
                Application: "Enterprise AI Knowledge Assistant",
                Environment: Environment.GetEnvironmentVariable(
                    "ASPNETCORE_ENVIRONMENT") ?? "Unknown",
                Timestamp: DateTimeOffset.UtcNow
            );
        }
    }
}
