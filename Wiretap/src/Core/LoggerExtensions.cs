using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using Microsoft.Extensions.Logging;
using Wiretap.Core.Events;
using Wiretap.Core.Scopes;
using Wiretap.Data;
using Wiretap.Util;
using Wiretap.Util.Logging;

namespace Wiretap.Core;

public static class LoggerExtensions
{
    extension(ILogger logger)
    {
        public SnapLogger Snap(string about)
        {
            return new SnapLogger(logger, about);
        }

        public SnapLogger Snap<TAbout>() => logger.Snap(typeof(TAbout).Name);

        public PropertyLogger With(params (string Name, object? Value)[] properties)
        {
            return PropertyLogger.With(logger, properties);
        }

        public PropertyLogger With<T>(T toast) where T : ActivityToast
        {
            return logger.With((ActivityToast.Key, toast.Value));
        }

        public PropertyLogger WithToast(string toast)
        {
            return logger.With((ActivityToast.Key, toast));
        }

        /// <summary>Add 'content=baseline' property to the log.</summary>
        public PropertyLogger Baseline => logger.With(ActivityStory.Baseline);

        /// <summary>Add 'content=internal' property to the log.</summary>
        public PropertyLogger Internal => logger.With(ActivityStory.Internal);

        /// <summary>Add 'content=metadata' property to the log.</summary>
        public PropertyLogger Metadata => logger.With(ActivityStory.Metadata);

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
            return PropertyLogger.With(logger,
            [
                ("source.func", member),
                ("source.file", file),
                ("source.line", line),
            ]);
        }
    }
}
