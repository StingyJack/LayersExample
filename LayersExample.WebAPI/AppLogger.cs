namespace LayersExample.WebAPI
{
    using System;
    using System.Diagnostics;
    using System.Runtime.CompilerServices;
    using LayersExample.Common;

    /// <summary>
    ///     Provides an adapter for the application to use for logging. This is useful when you need to change
    ///     the underlying logger you can just do it here and not in every code file that uses the logger. 
    ///     Better logging is something you want to be able to adopt easily. 
    /// </summary>
    public class AppLogger : ILogger
    {
        /// <inheritdoc />
        public IDisposable BeginScope<TState>(TState state) where TState : notnull => throw new NotImplementedException();
        
        /// <inheritdoc />
        public bool IsEnabled(LogLevel logLevel) => true;
        
        /// <inheritdoc />
        public void Log<TState>(LogLevel logLevel, EventId eventId, TState state, Exception exception, Func<TState, Exception, string> formatter)
        {
            switch (logLevel)
            {
                case LogLevel.Trace:
                case LogLevel.Debug:
                case LogLevel.Information:
                case LogLevel.Warning:
                    var infoMsg = $"{DateTime.Now.ToString("HH:mm:ss:fff")} - {state}";
                    Console.WriteLine(infoMsg);
                    Trace.TraceInformation(infoMsg); //writes to the debug output window
                    break;

                case LogLevel.Error:
                case LogLevel.Critical:
                    var errMsg = $"{DateTime.Now.ToString("HH:mm:ss:fff")} - {state} - {exception}";
                    Console.Error.WriteLine(errMsg);
                    Trace.TraceError(errMsg); //writes to the debug output window
                    break;

                case LogLevel.None:
                default:
                    break;
            }
        }
    }

}
