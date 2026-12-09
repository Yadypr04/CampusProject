using CampusEvents.Services;
using Microsoft.Extensions.Time.Testing;
using Xunit;

namespace CampusEvents.Tests;

public class ApplicationTimeProviderTests
{
	[Theory]
	[InlineData(-1)]
	[InlineData(0)]
	[InlineData(1)]
	public void CampusClockEvaluatesTheExactStartInTheConfiguredZone(int minutesFromStart)
	{
		var start = new DateTime(2026, 4, 15, 12, 0, 0);
		var source = new FakeTimeProvider(new DateTimeOffset(start, TimeSpan.FromHours(-4))
			.ToUniversalTime().AddMinutes(minutesFromStart));
		source.SetLocalTimeZone(TimeZoneInfo.Utc);
		var campus = TimeZoneInfo.CreateCustomTimeZone("CampusTestZone", TimeSpan.FromHours(-4),
			"Campus test zone", "Campus test zone");
		var clock = new ApplicationTimeProvider(campus, source);

		Assert.Equal(start.AddMinutes(minutesFromStart), clock.GetLocalNow().DateTime);
		Assert.Equal(minutesFromStart < 0, start > clock.GetLocalNow().DateTime);
	}
}
