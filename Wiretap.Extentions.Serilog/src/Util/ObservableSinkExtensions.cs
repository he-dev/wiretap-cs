using System;
using Wiretap.Extensions.Serilog.Core;
using Wiretap.Extensions.Serilog.Data;

namespace Wiretap.Extensions.Serilog.Util;

public static class ObservableSinkExtensions
{
    /// <summary>
    /// Subscribes an unfiltered <c>LogEventBuffer</c>.
    /// </summary>
    /// <remarks>Convenience extension.</remarks>
    /// <param name="observableSink"></param>
    /// <param name="buffer"></param>
    /// <returns></returns>
    public static IDisposable SubscribeBuffer(this ObservableSink observableSink, out LogEventBuffer buffer)
    {
        buffer = new LogEventBuffer();
        return observableSink.Subscribe(buffer);
    }
}