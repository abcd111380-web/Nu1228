using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;


namespace 個人專題
{
    public partial class Frm體脂BMI計算 : Form
    {
        public Frm體脂BMI計算()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            // ========= 驗證 =========
            if (!double.TryParse(txtHeight.Text, out double height) || height <= 0 ||
                !double.TryParse(txtWeight.Text, out double weight) || weight <= 0 ||
                !double.TryParse(txtNeck.Text, out double neck) || neck <= 0 ||
                !double.TryParse(txtWaist.Text, out double waist) || waist <= 0 ||
                !int.TryParse(txtAge.Text, out int age))
            {
                MessageBox.Show("請正確填寫所有數值欄位");
                return;
            }

            bool isFemale = cmbGender.SelectedItem?.ToString() == "女";

            double hip = 0;
            if (isFemale && (!double.TryParse(txtHip.Text, out hip) || hip <= 0))
            {
                MessageBox.Show("女性請輸入正確臀圍");
                return;
            }

            // ========= BMI =========
            double bmi = weight / Math.Pow(height / 100, 2);
            string bmiCategory = GetBMICategory(bmi);

            // ========= 體脂率 =========
            double bodyFat;
            double heightIn = height / 2.54;
            double waistIn = waist / 2.54;
            double neckIn = neck / 2.54;
            double hipIn = hip / 2.54;

            if (isFemale)
            {
                bodyFat = 163.205 * Math.Log10(waistIn + hipIn - neckIn)
                        - 97.684 * Math.Log10(heightIn) - 78.387;
            }
            else
            {
                bodyFat = 86.010 * Math.Log10(waistIn - neckIn)
                        - 70.041 * Math.Log10(heightIn) + 36.76;
            }

            string bodyFatCategory = GetBodyFatCategory(bodyFat, !isFemale);

            // ========= BMR =========
            bool isMale = !isFemale;
            double bmr = 9.99 * weight + 6.25 * height - 4.92 * age + (isMale ? 5 : -161);




            // ========= 開啟結果頁 =========
            Frm體脂計算結果 result = new Frm體脂計算結果
            {
             
                 Height = height,
                Weight = weight,
                Age = age,

                waist = (int)waist,
                hip = (int)hip,
                neck = (int)neck,
                Gender = cmbGender.SelectedItem.ToString(),

                BMI = bmi,
                BodyFat = bodyFat,
                BMR = bmr

            };

            result.txtBMI.Text = $"{bmi:F2}\r\n{bmiCategory}";
            result.txtBodyFat.Text = $"{bodyFat:F2}%\r\n{bodyFatCategory}";
            result.txtBMR.Text = $"{bmr:F0} 大卡";

            result.ShowDialog();
        }

        // ===== 分類方法 =====
        private string GetBMICategory(double bmi)
        {
            if (bmi < 18.5) return "體重過輕";
            if (bmi < 24) return "正常";
            if (bmi < 27) return "過重";
            if (bmi < 30) return "輕度肥胖";
            if (bmi < 35) return "中度肥胖";
            return "重度肥胖";
        }


        private void btnClear_Click(object sender, EventArgs e)
        {
            txtHeight.Clear();
            txtWeight.Clear();
            txtAge.Clear();
            txtNeck.Clear();
            txtWaist.Clear();
            txtHip.Clear();
            cmbGender.SelectedIndex = 0; // 假設第0項是「男」
        }


        private string GetBodyFatCategory(double bodyFat, bool isMale)
        {
            if (isMale)
            {
                if (bodyFat < 8) return "極低（運動員等級）";
                if (bodyFat < 14) return "優秀（健身者）";
                if (bodyFat < 18) return "良好";
                if (bodyFat < 25) return "一般";
                return "偏高";
            }
            else
            {
                if (bodyFat < 15) return "極低（運動員等級）";
                if (bodyFat < 21) return "優秀（健身者）";
                if (bodyFat < 25) return "良好";
                if (bodyFat < 32) return "一般";
                return "偏高";
            }
        }
    }
    }
    

