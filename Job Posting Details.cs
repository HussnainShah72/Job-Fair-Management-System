using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;

namespace DB_PROJECT
{
    public partial class Job_Posting_Details : Form
    {
        private int jobPostingID;
        private string connectionString = "Data Source=DESKTOP-20M8ULO\\SQLEXPRESS;Initial Catalog=projectDB;Integrated Security=True;"; // Replace with your actual DB connection string

        public Job_Posting_Details(int jobPostingID)
        {
            InitializeComponent();
            this.jobPostingID = jobPostingID;
        }

        private void JobPostingDetailForm_Load(object sender, EventArgs e)
        {
            LoadJobPostingDetails();
        }

        private void LoadJobPostingDetails()
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                try
                {
                    conn.Open();
                    string query = @"
                        SELECT jp.JobTitle, c.CompanyName, jp.JobType, jp.SalaryRange, jp.RequiredSkills,
                               jp.Location, jp.Description, jf.FairName, jf.FairDate, jf.FairTime
                        FROM JobPostings jp
                        JOIN Companies c ON jp.CompanyID = c.CompanyID
                        JOIN JobFairEvents jf ON jp.JobFairID = jf.JobFairID
                        WHERE jp.JobPostingID = @JobPostingID";

                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@JobPostingID", jobPostingID);
                    SqlDataReader reader = cmd.ExecuteReader();

                    if (reader.Read())
                    {
                        txtJobTitle.Text = reader["JobTitle"].ToString();
                        txtCompany.Text = reader["CompanyName"].ToString();
                        txtJobType.Text = reader["JobType"].ToString();
                        txtSalary.Text = reader["SalaryRange"].ToString();
                        txtSkills.Text = reader["RequiredSkills"].ToString();
                        txtLocation.Text = reader["Location"].ToString();
                        txtDescription.Text = reader["Description"].ToString();
                        txtEvent.Text = reader["FairName"].ToString();
                        txtEventDate.Text = reader["FairDate"].ToString() + " at " + reader["FairTime"].ToString();
                    }
                    reader.Close();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error loading job posting details: " + ex.Message);
                }
            }
        }

        private void btnApply_Click(object sender, EventArgs e)
        {
            // Example placeholder logic. You should insert an Application record in your DB here.
            MessageBox.Show("Your application has been submitted.", "Application Sent", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            this.Close(); // Or return to the Browse form
        }
    }
}
