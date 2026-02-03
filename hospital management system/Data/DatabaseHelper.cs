using System;
using System.Data;
using System.Data.SqlClient;
using System.Reflection;

public class DatabaseHelper
{
    private string connectionString =
  @"Server=hospital1.crcmwoko8sws.eu-north-1.rds.amazonaws.com,1433;
    Database=HospitalDB;
    User Id=ProjectUser;
    Password=StrongPassword123!;
    Encrypt=True;
    TrustServerCertificate=True;";
    private string _connString;

    public DataTable GetData(string procedure)
    {
        using (SqlConnection con = new SqlConnection(connectionString))
        {
            SqlDataAdapter da = new SqlDataAdapter(procedure, con);
            da.SelectCommand.CommandType = CommandType.StoredProcedure;
            DataTable dt = new DataTable();
            da.Fill(dt);
            return dt;
        }
    }

    public int InsertDoctor(hospital_management_system.Models.Doctor d)
    {
        using (var conn = new SqlConnection(connectionString))
        using (var cmd = new SqlCommand("usp_InsertDoctor", conn))
        {
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@Name", d.Name ?? (object)DBNull.Value);
            cmd.Parameters.AddWithValue("@Address", d.Address ?? (object)DBNull.Value);
            cmd.Parameters.AddWithValue("@County", d.County ?? (object)DBNull.Value);
            cmd.Parameters.AddWithValue("@Age", d.Age);
            cmd.Parameters.AddWithValue("@Phone", d.Phone ?? (object)DBNull.Value);
            cmd.Parameters.AddWithValue("@Email", d.Email ?? (object)DBNull.Value);
            cmd.Parameters.AddWithValue("@Pay", d.Pay);
            conn.Open();
            var res = cmd.ExecuteScalar();
            return Convert.ToInt32(res);
        }
    }


    public int InsertNurse(hospital_management_system.Models.Nurse n)
    {
        using (var conn = new SqlConnection(connectionString))
        using (var cmd = new SqlCommand("usp_InsertNurse", conn))
        {
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@Name", n.Name ?? (object)DBNull.Value);
            cmd.Parameters.AddWithValue("@Address", n.Address ?? (object)DBNull.Value);
            cmd.Parameters.AddWithValue("@County", n.County ?? (object)DBNull.Value);
            cmd.Parameters.AddWithValue("@Age", n.Age);
            cmd.Parameters.AddWithValue("@Phone", n.Phone ?? (object)DBNull.Value);
            cmd.Parameters.AddWithValue("@Email", n.Email ?? (object)DBNull.Value);
            cmd.Parameters.AddWithValue("@Hours", n.Hours);
            cmd.Parameters.AddWithValue("@Gender", n.Gender ?? (object)DBNull.Value);
            conn.Open();
            var res = cmd.ExecuteScalar();
            return Convert.ToInt32(res);
        }
    }

    public int InsertPatient(hospital_management_system.Models.Patient p)
    {
        using (var conn = new SqlConnection(connectionString))
        using (var cmd = new SqlCommand("usp_InsertPatient", conn))
        {
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@Name", p.Name ?? (object)DBNull.Value);
            cmd.Parameters.AddWithValue("@Address", p.Address ?? (object)DBNull.Value);
            cmd.Parameters.AddWithValue("@County", p.County ?? (object)DBNull.Value);
            cmd.Parameters.AddWithValue("@Age", p.Age);
            cmd.Parameters.AddWithValue("@Phone", p.Phone ?? (object)DBNull.Value);
            cmd.Parameters.AddWithValue("@Email", p.Email ?? (object)DBNull.Value);
            cmd.Parameters.AddWithValue("@PatientNumber", p.PatientNumber ?? (object)DBNull.Value);
            conn.Open();
            var res = cmd.ExecuteScalar();
            return Convert.ToInt32(res);
        }
    }
}
