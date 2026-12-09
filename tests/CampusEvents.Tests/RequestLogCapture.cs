using System.Collections.Concurrent;
using Microsoft.Extensions.Logging;

namespace CampusEvents.Tests;

// Captura mensajes en memoria durante una sola prueba.
internal sealed class RequestLogCapture : ILoggerProvider
{
	public ConcurrentQueue<(string Category, string Message)> Entries { get; } = new();

	public ILogger CreateLogger(string categoryName) => new CaptureLogger(categoryName, Entries);

	public void Dispose() { }

	private sealed class CaptureLogger(
		string category, ConcurrentQueue<(string Category, string Message)> entries) : ILogger
	{
		public IDisposable? BeginScope<TState>(TState state) where TState : notnull => null;

		public bool IsEnabled(LogLevel logLevel) => true;

		public void Log<TState>(LogLevel logLevel, EventId eventId, TState state,
			Exception? exception, Func<TState, Exception?, string> formatter)
		{
			entries.Enqueue((category, formatter(state, exception)));
		}
	}
}
