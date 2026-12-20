using System;
using System.Diagnostics;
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
        public ActivityScope BeginScopeAbout(string about, params ReadOnlySpan<LogEventProperty> properties)
        {
            return ActivityScope.Push(logger, about, properties);
        }

        public ActivityScope BeginScopeAbout(Activity activity, params ReadOnlySpan<LogEventProperty> properties)
        {
            return ActivityScope.Push(logger, activity, properties);
        }

        public ActivityScope BeginScopeAboutCaller(ReadOnlySpan<LogEventProperty> properties = default, [CallerMemberName] string member = "")
        {
            return ActivityScope.Push(logger, member, properties);
        }

        public WiredLogger Wired => logger as WiredLogger ?? new WiredLogger(logger);

        public IDisposable BeginScopeWith(params ReadOnlySpan<LogEventProperty> properties)
        {
            return PropertyScope.Push(logger, properties);
        }
    }
}
