using EindopdrachtOOD.Device;
using EindopdrachtOOD.Device.DeviceTypes;
//UTF 8 encoding
using System.Text;
Console.OutputEncoding = Encoding.UTF8;
Console.InputEncoding = Encoding.UTF8;


var laser = new LaserCutter();
var solderingStation = new SolderingStation();
var threeDPrinter = new ThreeDPrinter();
var vrSet = new VrSet();

var laserUsage = new SessionUsage(TimeSpan.FromMinutes(11));
decimal laserCost = laser.CalculateCost(laserUsage);
Console.WriteLine($"The price for the laser cutter: \r\n {laserCost:C}");


var solderingUsage = new SessionUsage(TimeSpan.FromHours(5));
decimal solderingCost = solderingStation.CalculateCost(solderingUsage);
Console.WriteLine($"The price for the soldering station: \r\n {solderingCost:C}");

var printerUsage = new SessionUsage(TimeSpan.FromMinutes(61), Grams: 50);
decimal printerCost = threeDPrinter.CalculateCost(printerUsage);
Console.WriteLine($"The price for the 3D Printer: \r\n {printerCost:C}");

var vrUsage = new SessionUsage(TimeSpan.FromHours(1));
decimal vrCost = vrSet.CalculateCost(printerUsage);
Console.WriteLine($"The price for the VR set: \r\n {vrCost:C}");
