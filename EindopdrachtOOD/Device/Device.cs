namespace EindopdrachtOOD.Device;

public abstract class Device
{
    public string Name;
    public string Location;
    DeviceStatus Status;
    public abstract decimal CalculateCost(SessionUsage usage);
    public abstract TimeSpan MaxDuration { get; }

    public bool IsTooLong(SessionUsage usage)
    {
        return usage.Duration > MaxDuration; // returns true if duration exceeds the maximum duration.
    }
}