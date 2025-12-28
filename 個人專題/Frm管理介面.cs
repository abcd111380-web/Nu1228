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
    public partial class Frm管理介面 : Form
    {
        public Frm管理介面()
        {
            InitializeComponent();
        }

        private void btnShowAll_Click(object sender, EventArgs e)
        {
            selectedMemberID = 0;

            LoadHealthRecords();
            LoadDietPlans();
            LoadCourseOrders();
        }

        void LoadMemberData()
        {
            string connString = Settings.Default.NorthwindConnectionString;

            using (SqlConnection conn = new SqlConnection(connString))
            {
                conn.Open();

                SqlDataAdapter adapter =
                    new SqlDataAdapter(
                        "SELECT MemberID, UserName, Role FROM [Member]", conn);

                DataTable table = new DataTable();
                adapter.Fill(table);

                dgvMember.DataSource = table;

               
            }
        }

        private void Frme管理介面_Load(object sender, EventArgs e)
        {
            //會員管理
            comboBoxRole.Items.Add("User");
            comboBoxRole.Items.Add("Admin");
            comboBoxRole.SelectedIndex = 0;
            LoadMemberData();

            //健康紀錄
            LoadHealthRecords();
            //飲食計劃
            LoadDietPlans();

            //課程管理
            LoadCourses();

            // 課程訂單
            LoadCourseOrders();

        }


        //會員管理
        private int selectedMemberID;

        private void dgvMember_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            DataGridViewRow row = dgvMember.Rows[e.RowIndex];

            selectedMemberID = Convert.ToInt32(row.Cells["MemberID"].Value);
            txtUserName.Text = row.Cells["UserName"].Value.ToString();
            comboBoxRole.Text = row.Cells["Role"].Value.ToString();

            // ⭐ 依會員刷新其他資料
            LoadHealthRecords();
            LoadDietPlans();
            LoadCourseOrders();
        }

        void ClearInput()
        {
            selectedMemberID = 0;
            txtUserName.Clear();
            txtPassword.Clear();
            comboBoxRole.SelectedIndex = 0;
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (selectedMemberID == 0)
            {
                MessageBox.Show("請先選擇會員");
                return;
            }

            string userName = txtUserName.Text.Trim();
            string role = comboBoxRole.Text;

            string connString = Settings.Default.NorthwindConnectionString;

            using (SqlConnection conn = new SqlConnection(connString))
            {
                conn.Open();

                SqlCommand cmd = new SqlCommand(
                    @"UPDATE [Member]
              SET UserName = @UserName,
                  Role = @Role
              WHERE MemberID = @MemberID", conn);

                cmd.Parameters.AddWithValue("@UserName", userName);
                cmd.Parameters.AddWithValue("@Role", role);
                cmd.Parameters.AddWithValue("@MemberID", selectedMemberID);

                cmd.ExecuteNonQuery();
            }

            MessageBox.Show("會員資料已更新！");
            LoadMemberData();

            ClearInput();
        }



        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (selectedMemberID == 0)
            {
                MessageBox.Show("請先選擇會員");
                return;
            }

            if (selectedMemberID == CurrentUser.MemberID)
            {
                MessageBox.Show("不能刪除目前登入的管理員");
                return;
            }

            DialogResult result = MessageBox.Show(
                "確定要刪除這位會員嗎？",
                "確認刪除",
                MessageBoxButtons.YesNo);

            if (result != DialogResult.Yes) return;

            string connString = Settings.Default.NorthwindConnectionString;

            using (SqlConnection conn = new SqlConnection(connString))
            {
                conn.Open();

                SqlCommand cmd = new SqlCommand(
                    "DELETE FROM [Member] WHERE MemberID = @MemberID", conn);

                cmd.Parameters.AddWithValue("@MemberID", selectedMemberID);
                cmd.ExecuteNonQuery();
            }

            MessageBox.Show("會員已刪除");
            LoadMemberData();
            ClearInput();
        }




        private void btnAdd_Click(object sender, EventArgs e)
        {
            string userName = txtUserName.Text.Trim();
            string password = txtPassword.Text.Trim();
            string role = comboBoxRole.Text;

            if (userName == "" || password == "")
            {
                MessageBox.Show("請輸入帳號與密碼");
                return;
            }

            string connString = Settings.Default.NorthwindConnectionString;

            using (SqlConnection conn = new SqlConnection(connString))
            {
                conn.Open();

                SqlCommand cmd = new SqlCommand(
                    @"INSERT INTO [Member](UserName, Password, Role)
              VALUES (@UserName, @Password, @Role)", conn);

                cmd.Parameters.AddWithValue("@UserName", userName);
                cmd.Parameters.AddWithValue("@Password", password);
                cmd.Parameters.AddWithValue("@Role", role);

                cmd.ExecuteNonQuery();
            }

            MessageBox.Show("新增會員成功！");
            LoadMemberData();


            ClearInput();

        }

        //健康紀錄
        void LoadHealthRecords()
        {
            //    using (SqlConnection conn =
            //        new SqlConnection(Settings.Default.NorthwindConnectionString))
            //    {
            //        SqlDataAdapter da = new SqlDataAdapter(@"
            //SELECT 
            //    hr.HealthRecordID,
            //    m.UserName,
            //    hr.Height,
            //    hr.Weight,
            //    hr.Age,
            //    hr.BMI,
            //    hr.BodyFat,
            //    hr.BMR,
            //    hr.Waist,
            //    hr.Hip,
            //    hr.Neck,
            //    hr.Gender,
            //    hr.RecordDate
            //FROM HealthRecord hr
            //JOIN Member m ON hr.MemberID = m.MemberID
            //ORDER BY hr.RecordDate DESC", conn);

            //        DataTable dt = new DataTable();
            //        da.Fill(dt);
            //        dgvHealthRecord.DataSource = dt;


            using (SqlConnection conn =
            new SqlConnection(Settings.Default.NorthwindConnectionString))
            {
                string sql = @"
        SELECT 
            hr.HealthRecordID,
            m.UserName,
            hr.Height,
            hr.Weight,
            hr.Age,
            hr.BMI,
            hr.BodyFat,
            hr.BMR,
            hr.Waist,
            hr.Hip,
            hr.Neck,
            hr.Gender,
            hr.RecordDate
        FROM HealthRecord hr
        JOIN Member m ON hr.MemberID = m.MemberID
        WHERE (@MemberID = 0 OR hr.MemberID = @MemberID)
        ORDER BY hr.RecordDate DESC";

                SqlDataAdapter da = new SqlDataAdapter(sql, conn);
                da.SelectCommand.Parameters.AddWithValue("@MemberID", selectedMemberID);

                DataTable dt = new DataTable();
                da.Fill(dt);
                dgvHealthRecord.DataSource = dt;
            }
        }

        private void btnDeleteHealth_Click(object sender, EventArgs e)
        {
            if (dgvHealthRecord.CurrentRow == null)
            {
                MessageBox.Show("請選擇紀錄");
                return;
            }

            int id = Convert.ToInt32(
                dgvHealthRecord.CurrentRow.Cells["HealthRecordID"].Value);

            if (MessageBox.Show("確定刪除這筆健康紀錄？",
                "確認", MessageBoxButtons.YesNo) == DialogResult.No)
                return;

            using (SqlConnection conn =
                new SqlConnection(Settings.Default.NorthwindConnectionString))
            {
                conn.Open();
                SqlCommand cmd = new SqlCommand(
                    "DELETE FROM HealthRecord WHERE HealthRecordID=@ID", conn);
                cmd.Parameters.AddWithValue("@ID", id);
                cmd.ExecuteNonQuery();
            }

            LoadHealthRecords();
        }


        //飲食計劃
        void LoadDietPlans()
        {
            //    using (SqlConnection conn =
            //        new SqlConnection(Settings.Default.NorthwindConnectionString))
            //    {
            //        SqlDataAdapter da = new SqlDataAdapter(@"
            //SELECT
            //    dp.DietPlanID,
            //    m.UserName,
            //    dp.TargetCalories,
            //    dp.Grain,
            //    dp.Protein,
            //    dp.Vegetable,
            //    dp.Fruit,
            //    dp.Dairy,
            //    dp.Fat,
            //    dp.CreateDate
            //FROM DietPlan dp
            //JOIN Member m ON dp.MemberID = m.MemberID
            //ORDER BY dp.CreateDate DESC", conn);

            //        DataTable dt = new DataTable();
            //        da.Fill(dt);
            //        dgvDietPlan.DataSource = dt;


            using (SqlConnection conn =
            new SqlConnection(Settings.Default.NorthwindConnectionString))
            {
                string sql = @"
        SELECT
            dp.DietPlanID,
            m.UserName,
            dp.TargetCalories,
            dp.Grain,
            dp.Protein,
            dp.Vegetable,
            dp.Fruit,
            dp.Dairy,
            dp.Fat,
            dp.CreateDate
        FROM DietPlan dp
        JOIN Member m ON dp.MemberID = m.MemberID
        WHERE (@MemberID = 0 OR dp.MemberID = @MemberID)
        ORDER BY dp.CreateDate DESC";

                SqlDataAdapter da = new SqlDataAdapter(sql, conn);
                da.SelectCommand.Parameters.AddWithValue("@MemberID", selectedMemberID);

                DataTable dt = new DataTable();
                da.Fill(dt);
                dgvDietPlan.DataSource = dt;
            }
        }






        //課程管理----------------------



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

                dgvCourse.DataSource = dt;

            }
        }

        private void dgvCourse_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            DataGridViewRow row = dgvCourse.Rows[e.RowIndex];

            txtCourseName.Text = row.Cells["CourseName"].Value.ToString();
            txtCoachName.Text = row.Cells["CoachName"].Value.ToString();
            txtDescription.Text = row.Cells["Description"].Value.ToString();
            txtCaloriesBurn.Text = row.Cells["CaloriesBurn"].Value.ToString();
            txtPrice.Text = row.Cells["Price"].Value.ToString();
            txtDuration.Text = row.Cells["Duration"].Value.ToString();
            chkIsActive.Checked = Convert.ToBoolean(row.Cells["IsActive"].Value);

            _selectedCourseID = Convert.ToInt32(row.Cells["CourseID"].Value);
        }







        private void btnAddCourse_Click(object sender, EventArgs e)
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

        private void btnUpdateCourse_Click(object sender, EventArgs e)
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


        private void btnDeleteCourse_Click(object sender, EventArgs e)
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


        //課程訂單
        void LoadCourseOrders()
        {
            //  using (SqlConnection conn =
            //      new SqlConnection(Settings.Default.NorthwindConnectionString))
            //  {
            //      SqlDataAdapter da = new SqlDataAdapter(
            //      @"SELECT 
            //  co.CourseOrderID,
            //  m.UserName AS 會員,
            //  c.CourseName AS 課程名稱,
            //  co.OrderDate AS 訂單日期,
            //  co.Status AS 狀態
            //FROM CourseOrder co
            //JOIN Member m ON co.MemberID = m.MemberID
            //JOIN Course c ON co.CourseID = c.CourseID
            //ORDER BY co.OrderDate DESC", conn);

            //      DataTable dt = new DataTable();
            //      da.Fill(dt);
            //      dgvCourseOrder.DataSource = dt;

            using (SqlConnection conn =
        new SqlConnection(Settings.Default.NorthwindConnectionString))
            {
                string sql = @"
        SELECT 
            co.CourseOrderID,
            m.UserName AS 會員,
            c.CourseName AS 課程名稱,
            co.OrderDate AS 訂單日期,
            co.Status AS 狀態
        FROM CourseOrder co
        JOIN Member m ON co.MemberID = m.MemberID
        JOIN Course c ON co.CourseID = c.CourseID
        WHERE (@MemberID = 0 OR co.MemberID = @MemberID)
        ORDER BY co.OrderDate DESC";

                SqlDataAdapter da = new SqlDataAdapter(sql, conn);
                da.SelectCommand.Parameters.AddWithValue("@MemberID", selectedMemberID);

                DataTable dt = new DataTable();
                da.Fill(dt);
                dgvCourseOrder.DataSource = dt;
            }
        }




                private void btnCancelOrder_Click(object sender, EventArgs e)
        {
            if (dgvCourseOrder.CurrentRow == null)
            {
                MessageBox.Show("請先選擇訂單");
                return;
            }

            int orderId = Convert.ToInt32(
                dgvCourseOrder.CurrentRow.Cells["CourseOrderID"].Value);

            using (SqlConnection conn =
                new SqlConnection(Settings.Default.NorthwindConnectionString))
            {
                conn.Open();
                SqlCommand cmd = new SqlCommand(
                    "UPDATE CourseOrder SET Status = N'已取消' WHERE CourseOrderID = @ID", conn);
                cmd.Parameters.AddWithValue("@ID", orderId);
                cmd.ExecuteNonQuery();
            }

            LoadCourseOrders();
            MessageBox.Show("✅ 訂單已取消");
        }

        private void btnReEnroll_Click(object sender, EventArgs e)
        {
            if (dgvCourseOrder.CurrentRow == null)
            {
                MessageBox.Show("請先選擇訂單");
                return;
            }

            string status =
                dgvCourseOrder.CurrentRow.Cells["狀態"].Value.ToString();

            if (status == "已報名")
            {
                MessageBox.Show("這筆訂單已經是報名狀態了 😊");
                return;
            }

            int orderId = Convert.ToInt32(
                dgvCourseOrder.CurrentRow.Cells["CourseOrderID"].Value);

            using (SqlConnection conn =
                new SqlConnection(Settings.Default.NorthwindConnectionString))
            {
                conn.Open();

                SqlCommand cmd = new SqlCommand(
                    @"UPDATE CourseOrder 
              SET Status = N'已報名', 
                  OrderDate = GETDATE()
              WHERE CourseOrderID = @ID", conn);

                cmd.Parameters.AddWithValue("@ID", orderId);
                cmd.ExecuteNonQuery();
            }

            LoadCourseOrders();
            MessageBox.Show("🎉 已重新報名成功！");
        }

        private void dgvCourseOrder_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            string status =
                dgvCourseOrder.Rows[e.RowIndex].Cells["狀態"].Value.ToString();

            btnCancelOrder.Enabled = (status == "已報名");
            btnReEnroll.Enabled = (status == "已取消");
        }

        private void btnDleteDietPlan_Click(object sender, EventArgs e)
        {
            if (dgvDietPlan.CurrentRow == null)
            {
                MessageBox.Show("請先選擇一筆飲食紀錄");
                return;
            }

            int dietPlanID = Convert.ToInt32(
                dgvDietPlan.CurrentRow.Cells["DietPlanID"].Value);

            DialogResult result = MessageBox.Show(
                "確定要刪除這筆飲食紀錄嗎？",
                "確認刪除",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (result != DialogResult.Yes) return;

            using (SqlConnection conn =
                new SqlConnection(Settings.Default.NorthwindConnectionString))
            {
                conn.Open();

                SqlCommand cmd = new SqlCommand(
                    "DELETE FROM DietPlan WHERE DietPlanID = @ID", conn);

                cmd.Parameters.AddWithValue("@ID", dietPlanID);
                cmd.ExecuteNonQuery();
            }

            MessageBox.Show("🗑 飲食紀錄已刪除");

            LoadDietPlans(); // ⭐ 重新載入
        }
    }
}



















    

