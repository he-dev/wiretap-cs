using System;
using Wiretap.Extensions.Serilog.Data;

namespace Wiretap.Extensions.Serilog.Core;

public static class ObservableSinkExtensions
{
    public static IDisposable SubscribeBuffer(this ObservableSink observableSink, out LogEventBuffer buffer)
    {
        buffer = new LogEventBuffer();
        return observableSink.Subscribe(buffer);
    }
}