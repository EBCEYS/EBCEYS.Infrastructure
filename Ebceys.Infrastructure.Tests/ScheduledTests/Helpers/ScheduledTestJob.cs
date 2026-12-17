using Quartz;

namespace Ebceys.Infrastructure.Tests.ScheduledTests.Helpers;

public class ScheduledTestJob : IJob
{
    public static int Times { get; private set; }
    public static bool IsCalled { get; private set; }

    public ValueTask Execute(IJobExecutionContext context, CancellationToken cancellationToken = default)
    {
        IsCalled = true;
        Times++;
        return ValueTask.CompletedTask;
    }
}