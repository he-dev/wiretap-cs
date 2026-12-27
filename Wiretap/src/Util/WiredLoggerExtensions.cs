using System;
using System.Runtime.CompilerServices;
using Wiretap.Data;

namespace Wiretap.Util;

public static class WiredLoggerExtensions
{
    extension(WiredLogger logger)
    {
        public WiredLogger Init => logger.Properties(ActivityEvent.Init);

        public WiredLogger InitWith(ActivityToast toast) => logger.Init.Properties(toast);

        public WiredLogger Tick => logger.Properties(ActivityEvent.Tick);

        public WiredLogger TickWith(ActivityToast toast) => logger.Tick.Properties(toast);

        public WiredLogger Veto => logger.Properties(ActivityEvent.Veto);

        public WiredLogger VetoWith(ActivityToast toast) => logger.Veto.Properties(toast);

        public WiredLogger Halt => logger.Properties(ActivityEvent.Halt);

        public WiredLogger HaltWith(ActivityToast toast) => logger.Halt.Properties(toast);

        public WiredLogger Fail => logger.Properties(ActivityEvent.Fail);

        public WiredLogger FailWith(ActivityToast toast) => logger.Fail.Properties(toast);

        public WiredLogger Okay => logger.Properties(ActivityEvent.Okay);

        public WiredLogger OkayWith(ActivityToast toast) => logger.Okay.Properties(toast);

        /// <summary>Adds 'content=baseline' property to the log.</summary>
        public WiredLogger Baseline => logger.Properties(ActivityStory.Baseline);

        /// <summary>Adds 'content=internal' property to the log.</summary>
        public WiredLogger Internal => logger.Properties(ActivityStory.Internal);

        /// <summary>Adds the <c>activity.story</c> property.</summary>
        public WiredLogger Metadata => logger.Properties(ActivityStory.Metadata);

        /// <summary> Adds the <c>activity.duration_ms</c> property.</summary>
        public WiredLogger Duration(TimeSpan timeSpan)
        {
            return logger.Properties((ActivityTiming.DurationMs.Name, (long)timeSpan.TotalMilliseconds));
        }

        /// <summary>Adds the <c>activity.elapsed_ms</c> property.</summary>
        public WiredLogger Elapsed(TimeSpan timeSpan)
        {
            return logger.Properties((ActivityTiming.ElapsedMs.Name, (long)timeSpan.TotalMilliseconds));
        }

        public WiredLogger CallerInfo([CallerMemberName] string member = "", [CallerFilePath] string file = "", [CallerLineNumber] int line = 0)
        {
            return logger.Properties(("source.func", member), ("source.file", file), ("source.line", line));
        }
    }
}
