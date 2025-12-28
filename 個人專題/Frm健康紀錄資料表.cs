using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using 個人專題.Properties;

namespace 個人專題
{
    public partial class Frm健康紀錄資料表 : Form
    {
        public Frm健康紀錄資料表()
        {
            InitializeComponent();
        }

        public void LoadHealthRecords()
        {
            string connString = Settings.Default.NorthwindConnectionString;

            using (SqlConnection conn = new SqlConnection(connString))
            {
                string sql = @"
        SELECT RecordDate, Age,Height, Weight, Gender,Waist,Hip,Neck,BMI, BodyFat, BMR
        FROM HealthRecord
        WHERE MemberID = @MemberID
        ORDER BY RecordDate DESC";

                SqlDataAdapter da = new SqlDataAdapter(sql, conn);
                da.SelectCommand.Parameters.AddWithValue("@MemberID", CurrentUser.MemberID);

                DataTable dt = new DataTable();
                da.Fill(dt);
                dataGridView1.AutoGenerateColumns = true;
                dataGridView1.DataSource = dt;

            }
        }

        private void Frm健康紀錄資料表_Load(object sender, EventArgs e)
        {
            LoadHealthRecords();
        }
    }
}
