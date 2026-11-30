using Xunit;
using ParkingApp;

namespace ParkingApp.Tests;

public class CarTests
{
    [Fact]
    public void Car_KeepsItsColor()
    {
        var car = new Car("11-111-11", "Lior", "Red");

        var result = car.GetColor();

        Assert.Equal("Red", result);
    }
}
