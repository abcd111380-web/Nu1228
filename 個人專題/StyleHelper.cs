using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace 個人專題
{
    public static class StyleHelper
    {
        public static void ApplyButtonStyle(Button btn)
        {
            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderSize = 1;
            btn.FlatAppearance.BorderColor = ThemeColor.Border;

            btn.BackColor = ThemeColor.Primary;
            btn.ForeColor = Color.White;
            btn.Font = new Font("Segoe UI", 8F, FontStyle.Bold);

            btn.Cursor = Cursors.Hand;
        }
        public static void ApplyTextBoxStyle(TextBox txt)
        {
            txt.BorderStyle = BorderStyle.FixedSingle;
            txt.BackColor = Color.White;
            txt.ForeColor = ThemeColor.Text;
            txt.Font = new Font("Segoe UI",8F);
        }
        public static void ApplyComboBoxStyle(ComboBox cb)
        {
            cb.FlatStyle = FlatStyle.Flat;
            cb.BackColor = Color.White;
            cb.ForeColor = ThemeColor.Text;
            cb.Font = new Font("Segoe UI", 8F);
        }
    }

}

