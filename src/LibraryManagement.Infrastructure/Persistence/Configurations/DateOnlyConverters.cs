using Microsoft.EntityFrameworkCore.Storage.ValueConversion;

namespace LibraryManagement.Infrastructure.Persistence.Configurations;

internal static class DateOnlyConverters
{
    public static readonly ValueConverter<DateOnly, DateTime> Required = new(
        value => value.ToDateTime(TimeOnly.MinValue),
        value => DateOnly.FromDateTime(value));

    public static readonly ValueConverter<DateOnly?, DateTime?> Optional = new(
        value => value.HasValue ? value.Value.ToDateTime(TimeOnly.MinValue) : null,
        value => value.HasValue ? DateOnly.FromDateTime(value.Value) : null);
}
