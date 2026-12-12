using System;
using System.Runtime.CompilerServices;
using Wiretap.Core;
using Wiretap.Data;

namespace Wiretap.Util;

public static class PropertyLoggerExtensions
{
    extension(PropertyLogger logger)
    {
        public PropertyLogger First => logger.Properties(ActivityEvent.First);

        public PropertyLogger Last => logger.Properties(ActivityEvent.Last);

        public PropertyLogger Beep => logger.Properties(ActivityEvent.Beep);

        /// <summary>Adds 'content=baseline' property to the log.</summary>
        public PropertyLogger Baseline => logger.Properties(ActivityStory.Baseline);

        /// <summary>Adds 'content=internal' property to the log.</summary>
        public PropertyLogger Internal => logger.Properties(ActivityStory.Internal);

        /// <summary>Adds 'content=metadata' property to the log.</summary>
        public PropertyLogger Metadata => logger.Properties(ActivityStory.Metadata);

        /// <summary> Adds the property <c>activity.duration_ms</c>. </summary>
        public PropertyLogger Duration(TimeSpan timeSpan) => logger.Properties(("activity.duration_ms", (long)timeSpan.TotalMilliseconds));

        public PropertyLogger Elapsed(TimeSpan timeSpan) => logger.Properties(("activity.elapsed_ms", (long)timeSpan.TotalMilliseconds));

        public PropertyLogger CallerInfo
        (
            [CallerMemberName] string member = "",
            [CallerFilePath] string file = "",
            [CallerLineNumber] int line = 0
        )
        {
            return logger.Properties(("source.func", member), ("source.file", file), ("source.line", line));
        }
    }
}