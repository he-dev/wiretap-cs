using System;
using System.Diagnostics;
using System.Linq;
using System.Runtime.CompilerServices;
using Microsoft.Extensions.Logging;
using Wiretap.Data;
using Wiretap.Util;

namespace Wiretap.Core;

public static class LoggerExtensions
{
    extension(ILogger logger)
    {
        // note: Using the suffix "About" to avoid C# picking the wrong overload which takes just T.
        public ActivityScope BeginScopeAbout(string about, (string Name, object? Value)[]? properties = null)
        {
            ArgumentException.ThrowIfNullOrEmpty(about);

            var activity = new Activity(about).Start();
            var scope = logger.BeginScopeWith(Properties(activity, properties));
            return new ActivityScope(about, scope, activity);
        }

        public ActivityScope BeginScopeAbout(Activity activity, (string Name, object? Value)[]? properties = null)
        {
            ArgumentNullException.ThrowIfNull(activity);

            if (activity.Id is null)
            {
                throw new ArgumentException("Activity has not been started.", nameof(activity));
            }

            if (activity.IsStopped)
            {
                throw new ArgumentException("Activity has already stopped.", nameof(activity));
            }

            var scope = logger.BeginScopeWith(Properties(activity, properties));
            return new ActivityScope(activity.OperationName, scope, null);
        }

        public ActivityScope BeginScopeAboutCaller((string Name, object? Value)[]? properties = null, [CallerMemberName] string member = "")
        {
            return logger.BeginScopeAbout(member, properties);
        }

        public PropertyLogger With => logger as PropertyLogger ?? new PropertyLogger(logger);

        public IDisposable? BeginScopeWith(params (string Name, object? Value)[] properties)
        {
            return logger.BeginScope(properties.ToDictionary());
        }
    }

    private static (string Name, object? Value)[] Properties(Activity activity, (string Name, object? Value)[]? properties) =>
    [
        ("activity.about", activity.OperationName), .. properties ?? [],
        ("trace.id", activity.TraceId.ToHexString()),
        ("trace.span_id", activity.SpanId.ToHexString()),
        ("trace.parent_id", activity.ParentSpanId == default ? null : activity.ParentSpanId.ToHexString())
    ];
}