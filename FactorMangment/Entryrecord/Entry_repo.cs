using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using FactorMangment.Common;

namespace FactorMangment.Entryrecord
{
    internal class Entry_repo
    {
        public bool AddEntry(EntryModel entry)
        {
            using (SqlConnection con = new SqlConnection(DB.ConnString()))
            {
                string query = "INSERT INTO EntryRecords (PersonId, VehicleId, EntryTime, EntryType) " +
                               "VALUES (@PersonId, @VehicleId, @EntryTime, @Type)";

                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@PersonId", (object)entry.PersonId ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@VehicleId", (object)entry.VehicleId ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@EntryTime", entry.EntryTime);
                cmd.Parameters.AddWithValue("@Type", entry.EntryType);

                con.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
        }

        // Mark exit time
        public bool MarkExit(EntryModel e)
        {
            using (SqlConnection con = new SqlConnection(DB.ConnString()))
            {
                string query = "UPDATE EntryRecords SET ExitTime=@ExitTime WHERE EntryId=@Id";

                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@ExitTime", e.ExitTime);
                cmd.Parameters.AddWithValue("@Id", e.EntryId);

                con.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
        }


        // Get all entries
        public DataTable GetAllEntries()
        {
            using (SqlConnection con = new SqlConnection(DB.ConnString()))
            {
                string query = "SELECT * FROM EntryRecords ORDER BY EntryTime DESC";
                SqlDataAdapter da = new SqlDataAdapter(query, con);
                DataTable dt = new DataTable();
                da.Fill(dt);
                return dt;
            }
        }
    }
}
