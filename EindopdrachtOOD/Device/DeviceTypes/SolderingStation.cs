namespace EindopdrachtOOD.Device.DeviceTypes;

public class SolderingStation : Device
{
    public override decimal CalculateCost(SessionUsage usage)
    {
        //The soldering station is free 
        return 0.00m; 
    }

    public override TimeSpan MaxDuration => TimeSpan.FromHours(4);
}