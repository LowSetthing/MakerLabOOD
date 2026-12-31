namespace EindopdrachtOOD.Device.DeviceTypes;

public class LaserCutter : Device
{
    private DateTime MaxSessionTime;
    
    public override decimal CalculateCost(SessionUsage usage)
    {
        double blocks = Math.Ceiling(usage.Duration.TotalMinutes / 10);
        decimal pricePerBlock = 1.00m;
        return (decimal)blocks * pricePerBlock;

    }

    public override TimeSpan MaxDuration => TimeSpan.FromHours(2);
}