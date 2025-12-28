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
    public partial class Frm推薦運動課程 : Form
    {
        public double BMI { get; set; }
        public double BMR { get; set; }
        public double BodyFat { get; set; }
        //public double TDEE { get; set; }
        public int MemberID { get; set; }

        string connString = Properties.Settings.Default.NorthwindConnectionString;
        public Frm推薦運動課程()
        {
            InitializeComponent();
        }

        private void Frm推薦運動課程_Load(object sender, EventArgs e)
        {
            lblBMI.Text = $"BMI: {BMI:F2}";
            lblBMR.Text = $"BMR: {BMR:F0} 大卡";
            lblBodyFat.Text = $"體脂率：{BodyFat:F1}%";
          
        }

        void HideCourseID(DataGridView dgv)
        {
            if (dgv.Columns.Contains("CourseID"))
                dgv.Columns["CourseID"].Visible = false;
        }



        void LoadCoursesBySql(string sql, DataGridView dgv)
        {
            using (SqlConnection conn =
                new SqlConnection(Settings.Default.NorthwindConnectionString))
            {
                SqlDataAdapter da = new SqlDataAdapter(sql, conn);
                DataTable dt = new DataTable();
                da.Fill(dt);
                dgv.DataSource = dt;         
                HideCourseID(dgv);
            }
        }

        void LoadAllCourses()
        {
            LoadCoursesBySql(@"
        SELECT 
            CourseID,
            CourseName,
            Description,
            CoachName,
            CaloriesBurn,
            Duration,
            Price,
            IsActive
        FROM Course
        WHERE IsActive = 1", dataGridView1);
        }

        void LoadLowIntensity()
        {
            LoadCoursesBySql(@"
        SELECT * FROM Course
        WHERE IsActive = 1 AND CaloriesBurn < 200", dataGridView2);
        }

        void LoadMediumIntensity()
        {
            LoadCoursesBySql(@"
        SELECT * FROM Course
        WHERE IsActive = 1 AND CaloriesBurn BETWEEN 200 AND 400", dataGridView3);
        }

        void LoadHighIntensity()
        {
            LoadCoursesBySql(@"
        SELECT * FROM Course
        WHERE IsActive = 1 AND CaloriesBurn > 400", dataGridView4);
        }


        private void tabControl1_SelectedIndexChanged(object sender, EventArgs e)
        {
            switch (tabControl1.SelectedIndex)
            {
                case 0:
                    LoadAllCourses();
                    break;
                case 1:
                    LoadLowIntensity();
                    break;
                case 2:
                    LoadMediumIntensity();
                    break;
                case 3:
                    LoadHighIntensity();
                    break;
            }
        }

        private void btnRegister_Click(object sender, EventArgs e)
        {
            //if (MemberID <= 0)
            //{
            //    MessageBox.Show("會員資料異常，請重新登入");
            //    return;
            //}

            //if (dataGridView1.CurrentRow == null)
            //{
            //    MessageBox.Show("請先選擇課程");
            //    return;
            //}

            //int courseId = Convert.ToInt32(
            //    dataGridView1.CurrentRow.Cells["CourseID"].Value);

            //using (SqlConnection conn =
            //    new SqlConnection(Settings.Default.NorthwindConnectionString))
            //{
            //    conn.Open();

            //    SqlCommand cmd = new SqlCommand(
            //        @"INSERT INTO CourseOrder (MemberID, CourseID)
            //  VALUES (@MemberID, @CourseID)", conn);

            //    cmd.Parameters.AddWithValue("@MemberID", this.MemberID);
            //    cmd.Parameters.AddWithValue("@CourseID", courseId);

            //    cmd.ExecuteNonQuery();
            //}

            //MessageBox.Show("✅ 課程報名成功！");
            if (MemberID <= 0)
            {
                MessageBox.Show("會員資料異常，請重新登入");
                return;
            }

            // 取得目前分頁中的 DataGridView
            DataGridView dgv = tabControl1.SelectedTab.Controls
                .OfType<DataGridView>()
                .FirstOrDefault();

            if (dgv == null || dgv.CurrentRow == null)
            {
                MessageBox.Show("請先選擇課程");
                return;
            }

            int courseId = Convert.ToInt32(
                dgv.CurrentRow.Cells["CourseID"].Value);

            using (SqlConnection conn =
                new SqlConnection(Properties.Settings.Default.NorthwindConnectionString))
            {
                conn.Open();

                SqlCommand cmd = new SqlCommand(
                    @"INSERT INTO CourseOrder (MemberID, CourseID)
              VALUES (@MemberID, @CourseID)", conn);

                cmd.Parameters.AddWithValue("@MemberID", MemberID);
                cmd.Parameters.AddWithValue("@CourseID", courseId);

                cmd.ExecuteNonQuery();
            }

            MessageBox.Show("✅ 課程報名成功！");
        }
        

           

        

        private void btnMyCourses_Click(object sender, EventArgs e)
        {
            Frm課程訂單_會員版_ f = new Frm課程訂單_會員版_();
            f.MemberID = CurrentUser.MemberID; // ⭐ 關鍵
            f.Show();
        }
        }

    }




