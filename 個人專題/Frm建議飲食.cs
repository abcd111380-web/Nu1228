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
    public partial class Frm建議飲食 : Form
    {
        public Frm建議飲食()
        {
            InitializeComponent();
        }

        // 🔹 本次計算結果（用來存資料）
        private int _calorie;
        private int _grain;
        private int _protein;
        private double _milk;
        private int _vegetable;
        private int _fruit;
        private int _oilNut;


        private void btnCalculate_Click(object sender, EventArgs e)
        {
            // 先清空所有顯示結果
            ClearResultTextBoxes();

            // 檢查輸入是否為有效整數
            if (!int.TryParse(txtCalorie.Text.Trim(), out int calorie))
            {
                MessageBox.Show("請輸入有效的熱量數字（整數）", "輸入錯誤",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // 可選：限制合理範圍
            if (calorie < 1000 || calorie > 4000)
            {
                MessageBox.Show("熱量需求通常在1000～4000大卡之間，請確認輸入是否正確", "範圍提示",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            // 國健署成人熱量階層對照表（最新版）
            var dietLevels = new Dictionary<int, (int Grain, int Protein, double Milk, int Veg, int Fruit, int OilNut)>
    {
        { 1200, (8,  3, 1.5, 3, 2, 3) },
        { 1500, (10, 4, 1.5, 3, 2, 4) },
        { 1800, (11, 5, 1.5, 4, 3, 5) },
        { 2000, (12, 6, 1.5, 4, 3, 6) },
        { 2200, (14, 7, 1.5, 4, 3, 6) },
        { 2500, (16, 8, 2.0, 5, 4, 7) },
        { 3000, (19, 9, 2.0, 5, 4, 9) }
    };

            // 找出最接近的熱量階層
            int closestLevel = dietLevels.Keys.First();
            int minDiff = Math.Abs(calorie - closestLevel);

            foreach (int level in dietLevels.Keys)
            {
                int diff = Math.Abs(calorie - level);
                if (diff < minDiff)
                {
                    minDiff = diff;
                    closestLevel = level;
                }
            }

            // 如果差超過150大卡，给提醒
            if (minDiff > 150)
            {
                MessageBox.Show(
                    $"您輸入的 {calorie} 大卡與標準階層差超過150大卡（最近為 {closestLevel} 大卡），\n建議諮詢營養師做個人化調整。",
                    "超出建議區間", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }


            var rec = dietLevels[closestLevel];

            _calorie = calorie;
            _grain = rec.Grain;
            _protein = rec.Protein;
            _milk = rec.Milk;
            _vegetable = rec.Veg;
            _fruit = rec.Fruit;
            _oilNut = rec.OilNut;

            txtGrain.Text = _grain.ToString();
            txtProtein.Text = _protein.ToString();
            txtMilk.Text = _milk.ToString();
            txtVegetable.Text = _vegetable.ToString();
            txtFruit.Text = _fruit.ToString();
            txtOilNut.Text = _oilNut.ToString();


        }

        private void ClearResultTextBoxes()
        {
            txtGrain.Text = "";
            txtProtein.Text = "";
            txtMilk.Text = "";
            txtVegetable.Text = "";
            txtFruit.Text = "";
            txtOilNut.Text = "";
         
        }

        private void SaveDietPlanToDatabase()
        {
            using (SqlConnection conn =
                new SqlConnection(Settings.Default.NorthwindConnectionString))
            {
                conn.Open();

                SqlCommand cmd = new SqlCommand(
                @"INSERT INTO DietPlan
        (MemberID, TargetCalories, Grain, Protein, Dairy,
         Vegetable, Fruit, Fat, CreateDate)
        VALUES
        (@MemberID, @TargetCalories, @Grain, @Protein, @Dairy,
         @Vegetable, @Fruit, @Fat, GETDATE())", conn);

                cmd.Parameters.AddWithValue("@MemberID", CurrentUser.MemberID);
                cmd.Parameters.AddWithValue("@TargetCalories", _calorie);
                cmd.Parameters.AddWithValue("@Grain", _grain);
                cmd.Parameters.AddWithValue("@Protein", _protein);
                cmd.Parameters.AddWithValue("@Dairy", _milk);
                cmd.Parameters.AddWithValue("@Vegetable", _vegetable);
                cmd.Parameters.AddWithValue("@Fruit", _fruit);
                cmd.Parameters.AddWithValue("@Fat", _oilNut);

                cmd.ExecuteNonQuery();
            }
        }





        private void btnSaveDiet_Click(object sender, EventArgs e)
        {
          
            if (CurrentUser.MemberID <= 0)
            {
                MessageBox.Show("請先登入會員");
                return;
            }

            if (_calorie == 0)
            {
                MessageBox.Show("請先計算飲食建議再儲存");
                return;
            }

            // 1️⃣ 存資料
            SaveDietPlanToDatabase();

            // 2️⃣ 開啟資料表頁
            Frm建議飲食資料表 frm = new Frm建議飲食資料表();
            frm.LoadDietPlans();   // 強制重新讀資料
            frm.Show();

            MessageBox.Show("✅ 飲食建議已儲存");


        }




    }
    }

