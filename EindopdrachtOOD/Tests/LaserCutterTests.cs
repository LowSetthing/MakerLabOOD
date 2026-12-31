using EindopdrachtOOD.Device;
using EindopdrachtOOD.Device.DeviceTypes;

public class LaserCutterTests
{
    [Theory]
    [InlineData(1, 1)]
    [InlineData(10, 1)]
    [InlineData(11, 2)]
    [InlineData(120, 12)]
    [InlineData(121, 13)]
    public void Cost_is_per_started_10_minutes(int minutes, decimal expected)
    {
        var laser = new LaserCutter();

        var cost = laser.CalculateCost(new SessionUsage(TimeSpan.FromMinutes(minutes)));

        Assert.Equal(expected, cost);
    }
}