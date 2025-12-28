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
    public partial class FrmCourseManage : Form
    {
        public FrmCourseManage()
        {
            InitializeComponent();
        }




        private void LoadCourses()
        {
            using (SqlConnection conn =
                new SqlConnection(Settings.Default.NorthwindConnectionString))
            {
                SqlDataAdapter da = new SqlDataAdapter(
                @"SELECT 
                CourseID,
                CourseName,
                CoachName,
                Description,
                CaloriesBurn,
                Price,
                Duration,
                IsActive
              FROM Course", conn);
                DataTable dt = new DataTable();
                da.Fill(dt);

                dataGridView1.DataSource = dt;

            }
        }




        private void FrmCourseManage_Load(object sender, EventArgs e)
        {
            LoadCourses();
         }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            DataGridViewRow row = dataGridView1.Rows[e.RowIndex];

            txtCourseName.Text = row.Cells["CourseName"].Value.ToString();
            txtCoachName.Text = row.Cells["CoachName"].Value.ToString();
            txtDescription.Text = row.Cells["Description"].Value.ToString();
            txtCaloriesBurn.Text = row.Cells["CaloriesBurn"].Value.ToString();
            txtPrice.Text = row.Cells["Price"].Value.ToString();
            txtDuration.Text = row.Cells["Duration"].Value.ToString();
            chkIsActive.Checked = Convert.ToBoolean(row.Cells["IsActive"].Value);

            _selectedCourseID = Convert.ToInt32(row.Cells["CourseID"].Value);
        }







        private void btnAdd_Click(object sender, EventArgs e)
        {
            using (SqlConnection conn =
                new SqlConnection(Settings.Default.NorthwindConnectionString))
            {
                conn.Open();

                SqlCommand cmd = new SqlCommand(
              
               @"INSERT INTO Course
              (CourseName, CoachName, Description, CaloriesBurn, Price, Duration, IsActive)
              VALUES
              (@Name, @Coach, @Desc, @Calories, @Price, @Duration, @IsActive)", conn);

                cmd.Parameters.AddWithValue("@Name", txtCourseName.Text);
                cmd.Parameters.AddWithValue("@Coach", txtCoachName.Text);
                cmd.Parameters.AddWithValue("@Desc", txtDescription.Text);
                cmd.Parameters.AddWithValue("@Calories", int.Parse(txtCaloriesBurn.Text));
                cmd.Parameters.AddWithValue("@Price", int.Parse(txtPrice.Text));
                cmd.Parameters.AddWithValue("@Duration", int.Parse(txtDuration.Text));
                cmd.Parameters.AddWithValue("@IsActive", chkIsActive.Checked);



                cmd.ExecuteNonQuery();
            }

            LoadCourses();
            MessageBox.Show("✅ 新增課程成功");
        }


        private int _selectedCourseID = 0;

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (_selectedCourseID == 0)
            {
                MessageBox.Show("請先選擇課程");
                return;
            }

            using (SqlConnection conn =
                new SqlConnection(Settings.Default.NorthwindConnectionString))
            {
                conn.Open();

                SqlCommand cmd = new SqlCommand(
                 @"UPDATE Course SET
              CourseName = @Name,
              CoachName = @Coach,
              Description = @Desc,
              CaloriesBurn = @Calories,
              Price = @Price,
              Duration = @Duration,
              IsActive = @IsActive
              WHERE CourseID = @ID", conn);

                cmd.Parameters.AddWithValue("@Name", txtCourseName.Text);
                cmd.Parameters.AddWithValue("@Coach", txtCoachName.Text);
                cmd.Parameters.AddWithValue("@Desc", txtDescription.Text);
                cmd.Parameters.AddWithValue("@Calories", int.Parse(txtCaloriesBurn.Text));
                cmd.Parameters.AddWithValue("@Price", int.Parse(txtPrice.Text));
                cmd.Parameters.AddWithValue("@Duration", int.Parse(txtDuration.Text));
                cmd.Parameters.AddWithValue("@IsActive", chkIsActive.Checked);
                cmd.Parameters.AddWithValue("@ID", _selectedCourseID);

                cmd.ExecuteNonQuery();
            }

            LoadCourses();
            MessageBox.Show("✏ 課程已更新");
        }


        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (_selectedCourseID == 0)
            {
                MessageBox.Show("請先選擇課程");
                return;
            }

            if (MessageBox.Show("確定要刪除這門課程？",
                "確認刪除", MessageBoxButtons.YesNo) == DialogResult.No)
                return;

            using (SqlConnection conn =
                new SqlConnection(Settings.Default.NorthwindConnectionString))
            {
                conn.Open();

                SqlCommand cmd = new SqlCommand(
                    "DELETE FROM Course WHERE CourseID=@ID", conn);
                cmd.Parameters.AddWithValue("@ID", _selectedCourseID);
                cmd.ExecuteNonQuery();
            }

            LoadCourses();
            ClearInputs();
        }

        private void ClearInputs()
        {
           
            txtCourseName.Clear();
            txtCoachName.Clear();
            txtDescription.Clear();
            txtCaloriesBurn.Clear();
            txtPrice.Clear();
            txtDuration.Clear();
            chkIsActive.Checked = true;
            _selectedCourseID = 0;
        }


    }



}

