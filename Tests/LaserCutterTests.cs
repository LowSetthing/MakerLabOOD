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
    [Theory]
    [InlineData (1, false)]
    [InlineData (120, false)]
    [InlineData (121, true)]
    
    public void Is_Outside_Max_Duration_Bounds(int minutes, bool isTooLong)
    {
        var laser = new LaserCutter();

        var outDuration = laser.IsTooLong(new SessionUsage(TimeSpan.FromMinutes(minutes)));
        
        Assert.Equal(outDuration, isTooLong);
    }
    [Theory]
    [InlineData (0)]
    [InlineData (-1)]
    public void Max_Duration_Is_Smaller_Than_Zero(int minutes) //Includes negative times, since negative is smaller than 0.
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => new SessionUsage(TimeSpan.FromMinutes(minutes)));
    }
}