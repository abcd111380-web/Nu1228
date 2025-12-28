using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using 個人專題.Properties;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace 個人專題
{
    public partial class Frm體脂計算結果 : Form
    {
        // 🔹 從前一頁接收的資料
        public double Height { get; set; }
        public double Weight { get; set; }
        public int Age { get; set; } 
        public string Gender { get; set; }
        public double waist { get; set; }
        public double hip { get; set; }
        public double neck { get; set; }
        public double BMI { get; set; }
        public double BodyFat { get; set; }
        public double BMR { get; set; }



        public Frm體脂計算結果()
        {
            InitializeComponent();
        }


        // 宣告一個私有變數來儲存 BMR（避免每次都從 TextBox 解析）
        private double _bmr = 0;


        // 統一計算與顯示 TDEE 的方法
        private void CalculateAndShowTDEE(double multiplier, string description)
        {
            double tdee = BMR * multiplier;

            MessageBox.Show(
                $"活動程度：{description}\n\n" +
                $"BMR：{BMR:F0} 大卡\n" +
                $"TDEE：{tdee:F0} 大卡",
                "TDEE 計算結果");

        }





        private void btnSedentary_Click(object sender, EventArgs e)
        {
            CalculateAndShowTDEE(1.2, "久坐型（幾乎不運動，辦公室上班族）");
        }


        private void btnLight_Click(object sender, EventArgs e)
        {
            CalculateAndShowTDEE(1.375, "輕度活動（每周運動1-3天）");
        }

        private void btnModerate_Click(object sender, EventArgs e)
        {
            CalculateAndShowTDEE(1.55, "中度活動（每周運動3-5天）");
        }

        private void btnActive_Click(object sender, EventArgs e)
        {
            CalculateAndShowTDEE(1.725, "高度活動（每周運動6-7天，重訓者）");
        }

        private void btnVeryActive_Click(object sender, EventArgs e)
        {
            CalculateAndShowTDEE(1.9, "極高度活動（專業運動員、体力勞動者）");
        }

        private void button7_Click(object sender, EventArgs e)
        {
            Frm建議飲食 fd = new Frm建議飲食();
            fd.Show();
        }





        private void SaveHealthRecordToDatabase()
        {
            using (SqlConnection conn =
             new SqlConnection(Settings.Default.NorthwindConnectionString))
            {
                conn.Open();

                SqlCommand cmd = new SqlCommand(


                @"INSERT INTO HealthRecord
(MemberID, Height, Weight, Age, BMI, BodyFat, BMR,
 Waist, Hip, Neck, Gender, RecordDate)
VALUES
(@MemberID, @Height, @Weight, @Age, @BMI, @BodyFat, @BMR,
 @Waist, @Hip, @Neck, @Gender, GETDATE())", conn);

                cmd.Parameters.AddWithValue("@MemberID", CurrentUser.MemberID);
                cmd.Parameters.AddWithValue("@Height", Height);
                cmd.Parameters.AddWithValue("@Weight", Weight);
                cmd.Parameters.AddWithValue("@Age", Age);
                cmd.Parameters.AddWithValue("@Gender", Gender);
                cmd.Parameters.AddWithValue("@Waist", waist);
                cmd.Parameters.AddWithValue("@Hip", hip);
                cmd.Parameters.AddWithValue("@Neck", neck);
                cmd.Parameters.AddWithValue("@BMI", BMI);
                cmd.Parameters.AddWithValue("@BodyFat", BodyFat);
                cmd.Parameters.AddWithValue("@BMR", BMR);

                cmd.ExecuteNonQuery();
            }
        }



        private void btnSaveHealthRecord_Click(object sender, EventArgs e)
        {
            if (CurrentUser.MemberID <= 0)
            {
                MessageBox.Show("登入狀態異常，請重新登入");
                return;
            }



            // 1存資料（你原本的 INSERT）
            SaveHealthRecordToDatabase();

            // 2️開啟紀錄表單
            Frm健康紀錄資料表 ftRecord = new Frm健康紀錄資料表();

            // 3️強制載入最新資料
            ftRecord.LoadHealthRecords();
            ftRecord.Show();

            MessageBox.Show("✅ 健康紀錄已儲存");

        }

        private void btnCourse_Click(object sender, EventArgs e)
        {
            Frm推薦運動課程 f = new Frm推薦運動課程();
            
                f.BMI = BMI;
                f.BMR = BMR;
                f.BodyFat = BodyFat;
                f.MemberID = CurrentUser.MemberID; // ⭐ 這一行一定要有
                f.Show();
            MessageBox.Show("CurrentUser.MemberID = " + CurrentUser.MemberID);

        }
    }
}
