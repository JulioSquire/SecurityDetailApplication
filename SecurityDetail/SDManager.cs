using System;
using System.Collections.Generic;
using System.Data.OleDb;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SecurityDetail
{
    public class SDManager
    {
        private readonly string _connString = @"Provider=Microsoft.ACE.OLEDB.16.0;Data Source=Applications.accdb;";
        private readonly string _personnelConnString = @"Provider=Microsoft.ACE.OLEDB.16.0;Data Source=SecurityPersonnel.accdb;";

        public List<Applicant> ApplicantList { get; private set; } = new List<Applicant>();

        public bool AddApplicant(Applicant applicant, out string errorMessage)
        {
            errorMessage = string.Empty;

            if (string.IsNullOrWhiteSpace(applicant.FullName))
            {
                errorMessage = "Full Name is required.";
                return false;
            }
            if (string.IsNullOrWhiteSpace(applicant.BodyType))
            {
                errorMessage = "Please select a Body Type.";
                return false;
            }
            if (applicant.Age < 18)
            {
                errorMessage = "Applicants must be at least 18 years old.";
                return false;
            }
            if (applicant.HeightCM <= 0 || applicant.WeightLB <= 0)
            {
                errorMessage = "Height and Weight must be greater than zero.";
                return false;
            }
            if (applicant.YearsOfExperience < 0)
            {
                errorMessage = "Years of Experience cannot be negative.";
                return false;
            }

            string sql = @"INSERT INTO ApplicantDetails 
                           ([FullName], [Age], [HeightCM], [WeightLB], [BodyType], [RelevantSkills], [YearsOfExperience], [Affiliations]) 
                           VALUES (?, ?, ?, ?, ?, ?, ?, ?)";

            try
            {
                using (OleDbConnection conn = new OleDbConnection(_connString))
                using (OleDbCommand cmd = new OleDbCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@FullName", applicant.FullName);
                    cmd.Parameters.AddWithValue("@Age", applicant.Age);
                    cmd.Parameters.AddWithValue("@Height", applicant.HeightCM);
                    cmd.Parameters.AddWithValue("@Weight", applicant.WeightLB);
                    cmd.Parameters.AddWithValue("@BodyType", applicant.BodyType);
                    cmd.Parameters.AddWithValue("@RelevantSkills", applicant.RelevantSkills);
                    cmd.Parameters.AddWithValue("@YearsExp", applicant.YearsOfExperience);
                    cmd.Parameters.AddWithValue("@Affiliations",
                        string.IsNullOrWhiteSpace(applicant.Affiliations) ? (object)DBNull.Value : applicant.Affiliations);

                    conn.Open();
                    int rowsAffected = cmd.ExecuteNonQuery();

                    if (rowsAffected > 0)
                    {
                        LoadAllApplicants();
                        return true;
                    }

                    errorMessage = "No rows were inserted.";
                    return false;
                }
            }
            catch (Exception ex)
            {
                errorMessage = "Database error: " + ex.Message;
                return false;
            }
        }

        public List<Applicant> LoadAllApplicants()
        {
            ApplicantList.Clear();
            string sql = "SELECT * FROM ApplicantDetails";

            using (OleDbConnection conn = new OleDbConnection(_connString))
            using (OleDbCommand cmd = new OleDbCommand(sql, conn))
            {
                conn.Open();
                using (OleDbDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        Applicant app = new Applicant
                        {
                            ApplicantID = Convert.ToInt32(reader["Applicant ID#"]),
                            FullName = reader["FullName"].ToString(),
                            Age = Convert.ToInt32(reader["Age"]),
                            HeightCM = Convert.ToDouble(reader["HeightCM"]),
                            WeightLB = Convert.ToDouble(reader["WeightLB"]),
                            BodyType = reader["BodyType"].ToString(),
                            RelevantSkills = reader["RelevantSkills"]?.ToString() ?? string.Empty,
                            YearsOfExperience = Convert.ToInt32(reader["YearsOfExperience"]),
                            Affiliations = reader["Affiliations"] == DBNull.Value ? string.Empty : reader["Affiliations"].ToString()
                        };

                        ApplicantList.Add(app);
                    }
                }
            }

            return ApplicantList;
        }

        public bool UpdateApplicant(Applicant applicant, out string errorMessage)
        {
            errorMessage = string.Empty;

            if (string.IsNullOrWhiteSpace(applicant.FullName))
            {
                errorMessage = "Full Name cannot be empty.";
                return false;
            }
            if (applicant.Age < 18)
            {
                errorMessage = "Applicants must be at least 18 years old.";
                return false;
            }

            string sql = @"UPDATE ApplicantDetails 
                   SET [FullName] = ?, [Age] = ?, [HeightCM] = ?, [WeightLB] = ?, 
                       [BodyType] = ?, [RelevantSkills] = ?, [YearsOfExperience] = ?, [Affiliations] = ?
                   WHERE [Personnel ID#] = ?";

            try
            {
                using (OleDbConnection conn = new OleDbConnection(_connString))
                using (OleDbCommand cmd = new OleDbCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@FullName", applicant.FullName);
                    cmd.Parameters.AddWithValue("@Age", applicant.Age);
                    cmd.Parameters.AddWithValue("@Height", applicant.HeightCM);
                    cmd.Parameters.AddWithValue("@Weight", applicant.WeightLB);
                    cmd.Parameters.AddWithValue("@BodyType", applicant.BodyType);
                    cmd.Parameters.AddWithValue("@RelevantSkills", applicant.RelevantSkills);
                    cmd.Parameters.AddWithValue("@YearsExp", applicant.YearsOfExperience);
                    cmd.Parameters.AddWithValue("@Affiliations",
                        string.IsNullOrWhiteSpace(applicant.Affiliations) ? (object)DBNull.Value : applicant.Affiliations);
                    cmd.Parameters.AddWithValue("@ID", applicant.ApplicantID);

                    conn.Open();
                    int rowsAffected = cmd.ExecuteNonQuery();

                    if (rowsAffected > 0)
                    {
                        LoadAllApplicants();
                        return true;
                    }

                    errorMessage = "Record not found or no changes were saved.";
                    return false;
                }
            }
            catch (Exception ex)
            {
                errorMessage = "Database error: " + ex.Message;
                return false;
            }
        }

        public bool DeleteApplicant(int applicantId, out string errorMessage)
        {
            errorMessage = string.Empty;
            string sql = "DELETE FROM ApplicantDetails WHERE [Personnel ID#] = ?";

            try
            {
                using (OleDbConnection conn = new OleDbConnection(_connString))
                using (OleDbCommand cmd = new OleDbCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@ID", applicantId);

                    conn.Open();
                    int rowsAffected = cmd.ExecuteNonQuery();

                    if (rowsAffected > 0)
                    {
                        LoadAllApplicants();
                        return true;
                    }

                    errorMessage = "Record could not be found.";
                    return false;
                }
            }
            catch (Exception ex)
            {
                errorMessage = "Database error: " + ex.Message;
                return false;
            }
        }

    }
}
