using System;
using Wiretap.Extensions.Serilog.Data;

namespace Wiretap.Extensions.Serilog.Core;

public static class ForkLoggingExtensions
{
    public static IDisposable IntoMemory(this ForkLogging forkLogging, out InMemoryFork fork)
    {
        fork = new InMemoryFork();
        return forkLogging.Into(fork);
    }
}