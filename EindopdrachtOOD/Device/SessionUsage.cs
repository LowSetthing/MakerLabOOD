using System.Runtime.CompilerServices;

namespace EindopdrachtOOD.Device;

public record SessionUsage(TimeSpan Duration, decimal Grams = 0)
{
    public TimeSpan Duration { get; } = Duration > TimeSpan.Zero
        ? Duration
        : throw new ArgumentOutOfRangeException(nameof(Duration), "Duration must be greater than zero");
};