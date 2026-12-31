namespace EindopdrachtOOD.Device.DeviceTypes;

public class ThreeDPrinter : Device
{
    public override decimal CalculateCost(SessionUsage usage)
    {
        double blocks = Math.Ceiling(usage.Duration.TotalHours);
        decimal pricePerBlock = 0.50m;
        return (usage.Grams * (decimal)0.05) + ((decimal)blocks * pricePerBlock);
    }

    public override TimeSpan MaxDuration => TimeSpan.FromHours(12);
}