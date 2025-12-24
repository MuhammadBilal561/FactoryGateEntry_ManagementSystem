using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FactorMangment.Vehicle
{
    internal class VehicleModel
    {
        public int VehicleId { get; set; }
        public string VehicleNumber { get; set; }
        public string VehicleType { get; set; }   // Car, Bike, Truck
        public string OwnerName { get; set; }

        public VehicleModel() { }

        public VehicleModel(int id, string number, string type, string owner)
        {
            VehicleId = id;
            VehicleNumber = number;
            VehicleType = type;
            OwnerName = owner;
        }
    }
}
