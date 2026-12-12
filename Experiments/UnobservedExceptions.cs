using System;
using System.Threading.Tasks;
using System.Runtime.CompilerServices;

internal static class UnobservedExceptions
{
    private static async Task Main()
    {
        /*Task[] tasks =
        [
            FailAfterDelayAsync("first task", 200),
            FailAfterDelayAsync("second task", 100),
            SucceedAfterDelayAsync()
        ];

        Task allTask = Task.WhenAll(tasks);

        try
        {
            await allTask;
        }
        catch (Exception exception)
        {
            Console.WriteLine("Exception observed by await:");
            Console.WriteLine(exception);
        }

        Console.WriteLine();
        Console.WriteLine($"WhenAll task status: {allTask.Status}");
        Console.WriteLine("WhenAll task Exception property:");
        Console.WriteLine(allTask.Exception);*/

        TaskScheduler.UnobservedTaskException += (sender, e) =>
        {
            Console.Error.WriteLine($"{DateTime.UtcNow:O} [ERROR] Unobserved task exception{Environment.NewLine}{e.Exception}");
        };

        CreateFaultedTaskAndWait();
        GC.Collect();
        GC.WaitForPendingFinalizers();
        GC.Collect();
    }

    [MethodImpl(MethodImplOptions.NoInlining)]
    private static void CreateFaultedTaskAndWait()
    {
        Task task = FailAfterDelayAsync("unobserved task", 0);
        SpinWait.SpinUntil(() => task.IsCompleted);
    }

    private static async Task FailAfterDelayAsync(string name, int delayMilliseconds)
    {
        await Task.Delay(delayMilliseconds);
        throw new InvalidOperationException($"{name} failed");
    }

    private static async Task SucceedAfterDelayAsync()
    {
        await Task.Delay(150);
        Console.WriteLine("Successful task finished");
    }
}