using FSTodo.Api.Common.Interfaces;

namespace FSTodo.Api.Infrastructure.Clock;

public class DateTimeProvider : IDateTimeProvider
{
    public DateTime UtcDateTimeNow => DateTime.UtcNow;

    public DateOnly UtcDateOnly => new DateOnly(UtcDateTimeNow.Year, UtcDateTimeNow.Month, UtcDateTimeNow.Day);

    public TimeOnly UtcTimeOnly => new TimeOnly(UtcDateTimeNow.Hour, UtcDateTimeNow.Minute, UtcDateTimeNow.Second, UtcDateTimeNow.Millisecond);
}