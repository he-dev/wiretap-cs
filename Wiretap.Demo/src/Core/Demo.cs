using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using Wiretap.Core;
using Wiretap.Data;
using Wiretap.Extensions.Serilog.Core;
using Wiretap.Extensions.Serilog.Data;
using Wiretap.Util;

namespace Wiretap.Demo.Core;

public sealed class Demo(ILogger<Demo> logger, ObservableSink sink)
{
    public void ShowsActivityScopes()
    {
        Console.WriteLine("\nActivity scopes");

        using (logger.BeginScopeAbout("outer", ("language", "English")))
        {
            logger.Wired.LogInformation(
                "This message belongs to the {activity.about} activity.", Wired.FromScope);

            using (logger.BeginScopeAbout("inner"))
            {
                logger.Wired.LogInformation(
                    "The {activity.about} activity inherits the language {language:l} from its parent.",
                    Wired.FromScope, Wired.FromScope);
            }

            logger.Wired.LogInformation(
                "The nested scope has closed. The current activity is {activity.about} again.", Wired.FromScope);
        }
    }

    public async Task ShowsAsyncActivities()
    {
        Console.WriteLine("\nAsynchronous activities");

        using var parent = logger.BeginScopeAbout("parent");
        var tasks = new[] { "first", "second" }.Select(async name =>
        {
            logger.Wired.LogInformation(
                "The {TaskName:l} task inherits the {activity.about} activity.", name, Wired.FromScope);

            using var child = logger.BeginScopeAbout(name);
            await Task.Delay(10);

            logger.Wired.LogInformation(
                "After awaiting, the {TaskName:l} task resumes in its own {activity.about} activity.",
                name, Wired.FromScope);
        });

        await Task.WhenAll(tasks);
        logger.Wired.LogInformation(
            "Both tasks have finished. The current activity is still {activity.about}.", Wired.FromScope);
    }

    public void ShowsActivityEvents()
    {
        Console.WriteLine("\nActivity events");

        using (logger.BeginScopeAbout("completion"))
        {
            logger.Wired.Init.LogInformation("The init event marks the start of the activity.");
            logger.Wired.Tick.LogInformation("The first tick reports progress.");
            logger.Wired.Tick.LogInformation("A second tick reports further progress in the same activity.");
            logger.Wired.Okay.LogInformation(
                "The okay event marks successful completion after {activity.duration_ms} ms.", Wired.FromScope);
        }

        using (logger.BeginScopeAbout("interruption"))
        {
            logger.Wired.Init.LogInformation("This activity starts normally.");
            logger.Wired.Halt.LogInformation("The halt event records an interruption after the activity began.");
        }

        using (logger.BeginScopeAbout("failure"))
        {
            logger.Wired.Fail.LogWarning("The fail event records an unsuccessful outcome.");
        }

        using (logger.BeginScopeAbout("rejection"))
        {
            logger.Wired.Veto.LogInformation("The veto event records that the operation was prevented from starting.");
        }
    }

    public void ShowsCustomProperties()
    {
        Console.WriteLine("\nCustom properties");

        using var scope = logger.BeginScopeWith(("language", "English"), ("amount", 123.456));
        logger.Wired.LogInformation(
            "The scope supplies the language {language:l} and the message supplies the number {Number}.",
            Wired.FromScope, 42);

        logger.Wired.Properties(("language", "French")).LogInformation(
            "The logger overrides the language for this message with {language:l}.", Wired.FromScope);

        logger.Wired.LogInformation(
            "The scope still supplies {language:l}. The amount is displayed to two decimal places as {amount:F2}.",
            Wired.FromScope, Wired.FromScope);

        logger.Wired.LogInformation("This message requests a property that is absent from every scope: {missing:l}.", Wired.FromScope);
    }

    public void ShowsLogEventBuffer()
    {
        Console.WriteLine("\nLog event buffer");

        var buffer = new LogEventBuffer(Capacity.Max(2));
        using (sink.Subscribe(buffer))
        {
            for (var number = 1; number <= 3; number++)
            {
                logger.Wired.LogInformation(
                    "This is event {Number} of three sent to a buffer with room for two.", number);
            }
        }

        logger.Wired.LogInformation("The subscription has closed. This message will not enter the buffer.");
        Console.WriteLine($"The buffer retained {buffer.Count} events in arrival order.");
        Console.WriteLine($"Oldest retained event: {buffer[0].Scalar<int>("Number")}");
        Console.WriteLine($"Newest retained event: {buffer[^1].Scalar<int>("Number")}");
    }

    public void ShowsActivityIntel()
    {
        Console.WriteLine("\nActivity statistics");

        var intel = new ActivityIntel(typeof(Demo).FullName!, "sample");
        using (sink.Subscribe(intel))
        using (logger.BeginScopeAbout("batch"))
        {
            for (var number = 1; number <= 2; number++)
            {
                using var sample = logger.BeginScopeAbout("sample");
                logger.Wired.Init.LogInformation("Sample {Number} is in progress and has no outcome yet.", number);
                Thread.Sleep(10);
                logger.Wired.Okay.LogInformation(
                    "Sample {Number} completed successfully in {activity.duration_ms} ms.", number, Wired.FromScope);
            }

            using (logger.BeginScopeAbout("sample"))
            {
                logger.Wired.Veto.LogInformation("The third sample was declined and counts as a veto.");
            }

            logger.Wired.Okay.LogInformation("The batch has ended. ActivityIntel counts only activities named {ActivityName}.", "sample");
        }

        Console.WriteLine($"ActivityIntel grouped {intel.Total.Count} samples by outcome.");
        Console.WriteLine($"Successful completions: {intel["okay"].Count}, vetoes: {intel["veto"].Count}");
        Console.WriteLine($"The mean duration across all samples was {intel.Total.MeanMs:F2} ms.");
    }
}
