using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Data;
using System.Linq;
using System.Web;

namespace HospitalResearchSystem.App_Code
{
    public class PatientManager
    {
        // 获取所有患者
        public DataTable GetAllPatients()
        {
            string query = "SELECT * FROM Patient ORDER BY CreatedAt DESC";
            return DatabaseHelper.ExecuteQuery(query);
        }

        // 添加新患者
        public int AddPatient(string name, DateTime dob, string address, string phone)
        {
            string query = @"INSERT INTO Patient (Name, DOB, Address, PhoneNumber, CreatedAt) 
                        VALUES (@Name, @DOB, @Address, @Phone, GETDATE())";

            SqlParameter[] parameters = {
            new SqlParameter("@Name", name),
            new SqlParameter("@DOB", dob),
            new SqlParameter("@Address", address ?? ""),
            new SqlParameter("@Phone", phone ?? "")
        };

            return DatabaseHelper.ExecuteNonQuery(query, parameters);
        }

        // 根据ID获取患者
        public DataTable GetPatientById(int patientId)
        {
            string query = "SELECT * FROM Patient WHERE PatientID = @ID";
            SqlParameter[] parameters = {
            new SqlParameter("@ID", patientId)
        };
            return DatabaseHelper.ExecuteQuery(query, parameters);
        }
    }
}