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
    public partial class Frm課程訂單 : Form
    {
        string connString = Properties.Settings.Default.NorthwindConnectionString;

        public Frm課程訂單()
        {
            InitializeComponent();
        }

        void LoadMembers()
        {
            using (SqlConnection conn = new SqlConnection(connString))
            {
                SqlDataAdapter da = new SqlDataAdapter(
                    "SELECT MemberID, UserName FROM Member", conn);

                DataTable dt = new DataTable();
                da.Fill(dt);

                cmbMember.DisplayMember = "UserName";
                cmbMember.ValueMember = "MemberID";
                cmbMember.DataSource = dt;
            }
        }



        void LoadCourses()
        {
            using (SqlConnection conn = new SqlConnection(connString))
            {
                SqlDataAdapter da = new SqlDataAdapter(
                    "SELECT CourseID, CourseName FROM Course WHERE IsActive = 1", conn);

                DataTable dt = new DataTable();
                da.Fill(dt);

                cmbCourse.DisplayMember = "CourseName";
                cmbCourse.ValueMember = "CourseID";
                cmbCourse.DataSource = dt;
            }
        }
        void LoadStatus()
        {
            cmbStatus.Items.Clear();
            cmbStatus.Items.Add("已報名");
            cmbStatus.Items.Add("取消");
            cmbStatus.Items.Add("完成");
            cmbStatus.SelectedIndex = 0;
        }




        void LoadCourseOrders()
        {
            using (SqlConnection conn = new SqlConnection(connString))
            {
                string sql = @"
        SELECT 
            co.CourseOrderID,
            co.MemberID,
            co.CourseID,
            m.UserName,
            c.CourseName,
            co.OrderDate,
            co.Status
        FROM CourseOrder co
        JOIN Member m ON co.MemberID = m.MemberID
        JOIN Course c ON co.CourseID = c.CourseID
        ORDER BY co.OrderDate DESC";

                SqlDataAdapter da = new SqlDataAdapter(sql, conn);
                DataTable dt = new DataTable();
                da.Fill(dt);
                dataGridView1.DataSource = dt;
            }
        }




        private void btnAdd_Click(object sender, EventArgs e)
        {
            using (SqlConnection conn = new SqlConnection(connString))
            {
                string sql = @"
        INSERT INTO CourseOrder (MemberID, CourseID, Status)
        VALUES (@MemberID, @CourseID, @Status)";

                SqlCommand cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@MemberID", cmbMember.SelectedValue);
                cmd.Parameters.AddWithValue("@CourseID", cmbCourse.SelectedValue);
                cmd.Parameters.AddWithValue("@Status", cmbStatus.Text);

                conn.Open();
                cmd.ExecuteNonQuery();
            }

            LoadCourseOrders();
        }





        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            DataGridViewRow row = dataGridView1.Rows[e.RowIndex];

            //cmbMember.Text = row.Cells["MemberName"].Value.ToString();
            //cmbCourse.Text = row.Cells["CourseName"].Value.ToString();
            //cmbStatus.Text = row.Cells["Status"].Value.ToString();

            cmbMember.SelectedValue = row.Cells["MemberID"].Value;
            cmbCourse.SelectedValue = row.Cells["CourseID"].Value;
            cmbStatus.Text = row.Cells["Status"].Value.ToString();


        }



        private void Frm課程訂單_Load(object sender, EventArgs e)
        {
            LoadMembers();
            LoadCourses();
            LoadStatus();
            LoadCourseOrders();
        }
    }
}
