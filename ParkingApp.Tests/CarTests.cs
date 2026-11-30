using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ParkingApp.Tests
{
    public class CarTests
    {
        [Fact]
        public void Car_Color()
        {
            Car car = new Car("77-88-98", "shalom", "green");
            car.GetColor();
        }
    }
}
