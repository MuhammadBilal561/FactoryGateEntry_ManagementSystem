using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using FactorMangment.Common;

namespace FactorMangment.Vehicle
{
    internal class Vehicle_repo
    {
        public bool AddVehicle(VehicleModel v)
        {
            using (SqlConnection con = new SqlConnection(DB.ConnString()))
            {
                string query = "INSERT INTO Vehicles (VehicleNumber, VehicleType, OwnerName) " +
                               "VALUES (@Number, @Type, @Owner)";
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@Number", v.VehicleNumber);
                cmd.Parameters.AddWithValue("@Type", v.VehicleType);
                cmd.Parameters.AddWithValue("@Owner", v.OwnerName);

                con.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
        }

        public DataTable GetAllVehicles()
        {
            using (SqlConnection con = new SqlConnection(DB.ConnString()))
            {
                string query = "SELECT * FROM Vehicles";
                SqlDataAdapter da = new SqlDataAdapter(query, con);
                DataTable dt = new DataTable();
                da.Fill(dt);
                return dt;
            }
        }

        //public bool DeleteVehicle(int vehicleId)
        //{
        //    using (SqlConnection con = new SqlConnection(DB.ConnString()))
        //    {
        //        string query = "DELETE FROM Vehicles WHERE VehicleId = @Id";
        //        SqlCommand cmd = new SqlCommand(query, con);
        //        cmd.Parameters.AddWithValue("@Id", vehicleId);
        //        con.Open();
        //        return cmd.ExecuteNonQuery() > 0;
        //    }
        //}

        public bool DeleteVehicle(int id)
        {
            using (SqlConnection con = new SqlConnection(DB.ConnString()))
            {
                string query = "DELETE FROM Vehicles WHERE VehicleId = @Id";

                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@Id", id);

                con.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
        }


        // Optional: Update vehicle
        public bool UpdateVehicle(VehicleModel v)
        {
            using (SqlConnection con = new SqlConnection(DB.ConnString()))
            {
                string query = "UPDATE Vehicles SET VehicleNumber=@Number, VehicleType=@Type, OwnerName=@Owner " +
                               "WHERE VehicleId=@Id";
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@Number", v.VehicleNumber);
                cmd.Parameters.AddWithValue("@Type", v.VehicleType);
                cmd.Parameters.AddWithValue("@Owner", v.OwnerName);
                cmd.Parameters.AddWithValue("@Id", v.VehicleId);
                con.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
        }
    }
}
