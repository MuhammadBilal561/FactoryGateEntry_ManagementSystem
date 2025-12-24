using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using FactorMangment.Common;

namespace FactorMangment.Person
{
    internal class Person_repo
    {
        public bool AddPerson(PersonModel p)
        {
            using (SqlConnection con = new SqlConnection(DB.ConnString()))
            {
                string query = "INSERT INTO Persons (Name, CNIC, Contact, PurposeOfVisit) " +
                               "VALUES (@Name, @CNIC, @Contact, @Purpose)";
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@Name", p.Name);
                cmd.Parameters.AddWithValue("@CNIC", p.CNIC);
                cmd.Parameters.AddWithValue("@Contact", p.Contact);
                cmd.Parameters.AddWithValue("@Purpose", p.PurposeOfVisit);

                con.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
        }

        public DataTable GetAllPersons()
        {
            using (SqlConnection con = new SqlConnection(DB.ConnString()))
            {
                string query = "SELECT * FROM Persons";
                SqlDataAdapter da = new SqlDataAdapter(query, con);
                DataTable dt = new DataTable();
                da.Fill(dt);
                return dt;
            }
        }

        //public bool DeletePerson(int personId)
        //{
        //    using (SqlConnection con = new SqlConnection(DB.ConnString()))
        //    {
        //        string query = "DELETE FROM Persons WHERE PersonId=@Id";
        //        SqlCommand cmd = new SqlCommand(query, con);
        //        cmd.Parameters.AddWithValue("@Id", personId);
        //        con.Open();
        //        return cmd.ExecuteNonQuery() > 0;
        //    }
        //}

        public bool DeletePerson(int id)
        {
            using (SqlConnection con = new SqlConnection(DB.ConnString()))
            {
                string query = "DELETE FROM Persons WHERE PersonId = @Id";

                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@Id", id);

                con.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
        }


    }

}
