using System.Data.Common;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore.Diagnostics;

namespace CampusEvents.Tests;

// Detiene al primer escritor con el bloqueo adquirido y observa la espera real del segundo en SQL Server.
internal sealed class EventLockObservation : DbCommandInterceptor
{
	private readonly TaskCompletionSource<int> _first = new(TaskCreationOptions.RunContinuationsAsynchronously);
	private readonly TaskCompletionSource<int> _second = new(TaskCreationOptions.RunContinuationsAsynchronously);
	private readonly TaskCompletionSource _release = new(TaskCreationOptions.RunContinuationsAsynchronously);

	public Task<int> FirstSession => _first.Task;
	public Task<int> SecondSession => _second.Task;

	public void Release() => _release.TrySetResult();

	public override ValueTask<InterceptionResult<DbDataReader>> ReaderExecutingAsync(
		DbCommand command, CommandEventData eventData, InterceptionResult<DbDataReader> result,
		CancellationToken cancellationToken = default)
	{
		if (_first.Task.IsCompleted && IsEventLock(command))
		{
			_second.TrySetResult(((SqlConnection)command.Connection!).ServerProcessId);
		}

		return ValueTask.FromResult(result);
	}

	public override async ValueTask<DbDataReader> ReaderExecutedAsync(
		DbCommand command, CommandExecutedEventData eventData, DbDataReader result,
		CancellationToken cancellationToken = default)
	{
		if (IsEventLock(command) && _first.TrySetResult(((SqlConnection)command.Connection!).ServerProcessId))
		{
			await _release.Task.WaitAsync(TimeSpan.FromSeconds(25), cancellationToken);
		}

		return result;
	}

	public static async Task WaitForBlockingAsync(string connectionString, int first, int second,
		CancellationToken cancellationToken)
	{
		await using var connection = new SqlConnection(connectionString);
		await connection.OpenAsync(cancellationToken);
		await using var command = connection.CreateCommand();
		command.CommandText = """
			SELECT COUNT(*) FROM sys.dm_exec_requests
			WHERE session_id = @waiting AND blocking_session_id = @holder
				AND wait_type LIKE 'LCK_M_%'
			""";
		command.Parameters.AddWithValue("@waiting", second);
		command.Parameters.AddWithValue("@holder", first);

		while ((int)(await command.ExecuteScalarAsync(cancellationToken))! == 0)
		{
			await Task.Delay(50, cancellationToken);
		}
	}

	private static bool IsEventLock(DbCommand command) =>
		command.CommandText.Contains("WITH (UPDLOCK, HOLDLOCK)", StringComparison.Ordinal);
}
