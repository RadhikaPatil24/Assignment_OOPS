using BikeRideSystem;
using System.Text;

internal class BikeRideApplication
{
    private static void Main(string[] args)

    {
        Console.OutputEncoding = Encoding.UTF8;
        Ride b = new BikeRide();

        Console.WriteLine(b.Charge(-1));

        b=new CarRide();

        Console.WriteLine( b.Charge(12));
    }
}