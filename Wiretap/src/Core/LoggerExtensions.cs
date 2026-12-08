using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Runtime.CompilerServices;
using Microsoft.Extensions.Logging;
using Wiretap.Core.Scopes;
using Wiretap.Data;
using Wiretap.Util.Logging;
using ActivityEvent = Wiretap.Data.ActivityEvent;

namespace Wiretap.Core;

public static class LoggerExtensions
{
    extension(ILogger logger)
    {
        public ILogger With(params (string Name, object? Value)[] properties)
        {
            var keyValuePairs = properties.Select(p => new KeyValuePair<string, object?>(p.Name, p.Value)).ToArray();
            return new PropertyLogger(logger, keyValuePairs);
        }

        /// <summary> Adds the property <c>activity.duration_ms</c>. </summary>
        public ILogger WithDuration(TimeSpan duration) => logger.With(("activity.duration_ms", (long)duration.TotalMilliseconds));

        public ILogger First => logger.With(ActivityEvent.First);

        public ILogger Last => logger.With(ActivityEvent.Last);

        public ILogger Beep => logger.With(ActivityEvent.Beep);

        /// <summary>Add 'content=baseline' property to the log.</summary>
        public ILogger Baseline => logger.With(ActivityStory.Baseline);

        /// <summary>Add 'content=internal' property to the log.</summary>
        public ILogger Internal => logger.With(ActivityStory.Internal);

        /// <summary>Add 'content=metadata' property to the log.</summary>
        public ILogger Metadata => logger.With(ActivityStory.Metadata);

        public ILogger Toast(string value) => logger.With(new ActivityBranch(value));

        public PropertyScope BeginScopeWith(params (string Name, object? Value)[] properties)
        {
            return PropertyScope.With(logger, properties);
        }

        public ActivityScope BeginScopeAbout
        (
            string about,
            (string Name, object? Value)[]? properties = null,
            Action<Activity>? configure = null
        )
        {
            return ActivityScope.About(logger, about, properties, configure);
        }

        public ActivityScope BeginScopeAbout<TAbout>
        (
            (string Name, object? Value)[]? properties = null,
            Action<Activity>? configure = null
        )
        {
            return logger.BeginScopeAbout(typeof(TAbout).Name, properties, configure);
        }

        public ActivityScope BeginScopeAboutCaller
        (
            (string Name, object? Value)[]? properties = null,
            [CallerMemberName] string member = ""
        )
        {
            return logger.BeginScopeAbout(member, properties);
        }

        public IDisposable ContinueScopeAbout
        (
            string about,
            string traceId,
            string? parentId = null,
            Action<Activity>? configure = null
        )
        {
            return ContinuationScope.About(logger, about, traceId, parentId, configure);
        }

        public ILogger WithCallerInfo
        (
            [CallerMemberName] string member = "",
            [CallerFilePath] string file = "",
            [CallerLineNumber] int line = 0
        )
        {
            return logger.With(("source.func", member), ("source.file", file), ("source.line", line));
        }
    }
}