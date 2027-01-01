using System;
using System.Diagnostics;
using System.Reactive.Linq;
using Serilog.Events;
using Wiretap.Extensions.Serilog.Data;

namespace Wiretap.Extensions.Serilog.Util;

public static class ObservableSinkExtensions
{
    /// <param name="source"></param>
    extension(IObservable<LogEvent> source)
    {
        /// <summary>Filters events to the trace active when this method is called.</summary>
        public IObservable<LogEvent> ForCurrentTrace()
        {
            // meta: Capture the trace here. During event delivery, Activity.Current belongs to the event's producer.
            var traceId = Activity.Current!.TraceId;
            return source.Where(e => e.TraceId == traceId);
        }

        /// <summary>
        /// Subscribes an unfiltered <c>LogEventBuffer</c>.
        /// </summary>
        /// <remarks>Convenience extension.</remarks>
        /// <param name="buffer"></param>
        /// <returns></returns>
        public IDisposable SubscribeBuffer(out LogEventBuffer buffer)
        {
            buffer = new LogEventBuffer();
            return source.Subscribe(buffer);
        }
    }
}