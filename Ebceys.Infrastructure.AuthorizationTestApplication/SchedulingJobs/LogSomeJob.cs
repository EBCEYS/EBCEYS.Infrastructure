using Quartz;

namespace Ebceys.Infrastructure.AuthorizationTestApplication.SchedulingJobs;

public class LogSomeJob(ILogger<LogSomeJob> logger) : IJob
{
    public ValueTask Execute(IJobExecutionContext context, CancellationToken cancellationToken = default)
    {
        logger.LogInformation("LogSomeJob");
        return ValueTask.CompletedTask;
    }
}