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
        public ActivityScope BeginScopeAbout(string about, (string Name, object? Value)[]? properties = null)
            => ActivityScope.Push(logger, about, properties);

        public ActivityScope BeginScopeAbout(Activity activity, (string Name, object? Value)[]? properties = null)
            => ActivityScope.Push(logger, activity, properties);

        public ActivityScope BeginScopeAboutCaller((string Name, object? Value)[]? properties = null, [CallerMemberName] string member = "")
            => ActivityScope.Push(logger, member, properties);

        public PropertyLogger With => logger as PropertyLogger ?? new PropertyLogger(logger);

        public IDisposable BeginScopeWith(params (string Name, object? Value)[] properties)
            => PropertyScope.Push(logger, properties);
    }
}
