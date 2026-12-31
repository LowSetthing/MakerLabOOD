namespace EindopdrachtOOD.Device.DeviceTypes;

public class VrSet : Device
{
    public override decimal CalculateCost(SessionUsage usage)
    {
        return 2.00m;
    }

    public override TimeSpan MaxDuration => TimeSpan.FromHours(1);
}