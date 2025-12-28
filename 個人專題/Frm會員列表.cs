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
    public partial class Frm會員列表 : Form
    {
        public Frm會員列表()
        {
            InitializeComponent();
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

                dataGridView1.DataSource = table;
            }
        }



        private void Frm會員列表_Load(object sender, EventArgs e)
        {
            comboBoxRole.Items.Add("User");
            comboBoxRole.Items.Add("Admin");
            comboBoxRole.SelectedIndex = 0;

            LoadMemberData();

            }
        


        private int selectedMemberID;
       

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            DataGridViewRow row = dataGridView1.Rows[e.RowIndex];

            selectedMemberID = Convert.ToInt32(row.Cells["MemberID"].Value);
            txtUserName.Text = row.Cells["UserName"].Value.ToString();
            comboBoxRole.Text = row.Cells["Role"].Value.ToString();

            
        }



        void ClearInput()
        {
            selectedMemberID = 0;
            txtUserName.Clear();
            txtPassword.Clear();
            comboBoxRole.SelectedIndex = 0;
        }





        //1228新增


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

    }
}




