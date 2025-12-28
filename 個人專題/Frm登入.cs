using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.Common;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using 個人專題.Properties;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace 個人專題
{
    public partial class Frm登入 : Form
    {
        public Frm登入()
        {
            InitializeComponent();
        }

        void ApplyTheme()
        {
            ApplyThemeRecursive(this.Controls);
        }

        void ApplyThemeRecursive(System.Windows.Forms.Control.ControlCollection controls)
        {
            foreach (System.Windows.Forms.Control ctrl in controls)
            {
                if (ctrl is System.Windows.Forms.Button btn)
                    StyleHelper.ApplyButtonStyle(btn);

                else if (ctrl is System.Windows.Forms.TextBox txt)
                    StyleHelper.ApplyTextBoxStyle(txt);

                else if (ctrl is System.Windows.Forms.ComboBox cb)
                    StyleHelper.ApplyComboBoxStyle(cb);

                if (ctrl.HasChildren)
                    ApplyThemeRecursive(ctrl.Controls);
            }
        }



        private void button3_Click(object sender, EventArgs e)
        {
           
            try
            {
                string userName = this.textBox1.Text;
                string password = this.textBox2.Text;

                string connString = Settings.Default.NorthwindConnectionString;

                using (SqlConnection conn = new SqlConnection(connString))
                {
                    conn.Open();

                    SqlCommand command = new SqlCommand();
                    command.Connection = conn;
                    command.CommandText =
                        "SELECT * FROM Member WHERE UserName=@UserName AND Password=@Password AND Role='User'";

                    command.Parameters.AddWithValue("@UserName", userName);
                    command.Parameters.AddWithValue("@Password", password);

                    SqlDataReader reader = command.ExecuteReader();

                    if (reader.Read())
                    {
                        // ⭐⭐⭐ 登入成功後「一定要存」
                        CurrentUser.MemberID = Convert.ToInt32(reader["MemberID"]);
                        CurrentUser.UserName = reader["UserName"].ToString();
                        CurrentUser.Role = reader["Role"].ToString();

                        MessageBox.Show("會員登入成功！");

                        Frm體脂BMI計算 fT = new Frm體脂BMI計算();
                        fT.Show();
                        this.Hide();
                    }

                    else
                    {
                        MessageBox.Show("帳號或密碼錯誤");
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        

        private void button4_Click(object sender, EventArgs e)
        {
            try
            {
                string userName = this.textBox1.Text;
                string password = this.textBox2.Text;

                string connString = Settings.Default.NorthwindConnectionString;

                using (SqlConnection conn = new SqlConnection(connString))
                {
                    conn.Open();

                    SqlCommand command = new SqlCommand();
                    command.Connection = conn;
                    command.CommandText =
                        "INSERT INTO Member(UserName, Password, Role) VALUES (@UserName, @Password, 'User')";

                    command.Parameters.AddWithValue("@UserName", userName);
                    command.Parameters.AddWithValue("@Password", password);

                    command.ExecuteNonQuery();

                    MessageBox.Show("建立帳號成功！");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                string userName = textBox4.Text;
                string password = textBox3.Text;

                string connString = Settings.Default.NorthwindConnectionString;

                using (SqlConnection conn = new SqlConnection(connString))
                {
                    conn.Open();

                    SqlCommand command = new SqlCommand();
                    command.Connection = conn;
                    command.CommandText =
                        "SELECT * FROM Member WHERE UserName=@UserName AND Password=@Password AND Role='Admin'";

                    command.Parameters.AddWithValue("@UserName", userName);
                    command.Parameters.AddWithValue("@Password", password);

                    SqlDataReader reader = command.ExecuteReader();

               

                    if (reader.Read())
                    {
                        CurrentUser.MemberID = Convert.ToInt32(reader["MemberID"]);
                        CurrentUser.UserName = reader["UserName"].ToString();
                        CurrentUser.Role = reader["Role"].ToString();

                        MessageBox.Show("登入成功");

                        Frm管理介面 frm = new Frm管理介面();
                        frm.Show();
                        this.Hide();
                    }
                    else
                    {
                        MessageBox.Show("管理者帳號或密碼錯誤");
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }

        }

        private void Frm登入_Load(object sender, EventArgs e)
        {
            ApplyTheme();
        }


       
    }
}
