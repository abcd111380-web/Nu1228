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

namespace 個人專題
{
    public partial class Frm課程訂單_會員版_ : Form
    {
        public int MemberID { get; set; }

        public Frm課程訂單_會員版_()
        {
            InitializeComponent();
        }

        void LoadMyCourses()
        {
            using (SqlConnection conn =
                new SqlConnection(Properties.Settings.Default.NorthwindConnectionString))
            {
                string sql = @"
            SELECT 
                c.CourseName,
                c.CoachName,
                c.Duration,
                c.CaloriesBurn,
                co.OrderDate,
                co.Status
            FROM CourseOrder co
            JOIN Course c ON co.CourseID = c.CourseID
            WHERE co.MemberID = @MemberID
            ORDER BY co.OrderDate DESC";

                SqlDataAdapter da = new SqlDataAdapter(sql, conn);
                da.SelectCommand.Parameters.AddWithValue("@MemberID", MemberID);

                DataTable dt = new DataTable();
                da.Fill(dt);
                dataGridView1.DataSource = dt;
            }
        }

        private void Frm課程訂單_會員版__Load(object sender, EventArgs e)
        {
            LoadMyCourses();
        }
    }
}
