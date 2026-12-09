namespace CampusEvents.Services;

// Aplica la zona configurada sin depender de la zona del servidor.
public sealed class ApplicationTimeProvider(TimeZoneInfo zone, TimeProvider source) : TimeProvider
{
	public override TimeZoneInfo LocalTimeZone => zone;

	public override DateTimeOffset GetUtcNow() => source.GetUtcNow();
}
