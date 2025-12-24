using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FactorMangment.Vehicle
{
    internal class VehicleService
    {
        private readonly Vehicle_repo _repo = new Vehicle_repo();

        public bool AddVehicle(VehicleModel v)
        {
            if (string.IsNullOrWhiteSpace(v.VehicleNumber))
                return false;

            if (string.IsNullOrEmpty(v.VehicleType))
                throw new Exception("Vehicle type cannot be empty");
            return _repo.AddVehicle(v);
        }

        public DataTable GetAllVehicles()
        {
            return _repo.GetAllVehicles();
        }

        //public bool DeleteVehicle(int id)
        //{
        //    return _repo.DeleteVehicle(id);
        //}
        public bool DeleteVehicle(int id)
        {
            return _repo.DeleteVehicle(id);
        }


        public bool UpdateVehicle(VehicleModel v)
        {
            return _repo.UpdateVehicle(v);
        }
    }
}
