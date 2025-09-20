using System;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace PasswordGenerator
{
    public partial class Form1 : Form
    {
        Random rnd = new Random();

        public Form1()
        {
            InitializeComponent();
        }

        private void btnGenerate_Click(object sender, EventArgs e)
        {
            StringBuilder password = new StringBuilder();

            try
            {
                // اگر کاراکترهای خاص انتخاب شدند
                if (chkSymbols.Checked)
                {
                    int count = int.Parse(txtSymbols.Text);
                    password.Append(GetRandomChars("!@#$%^&", count));
                }

                // اگر حروف بزرگ انتخاب شدند
                if (chkUpper.Checked)
                {
                    int count = int.Parse(txtUpper.Text);
                    password.Append(GetRandomChars("ABCDEFGHIJKLMNOPQRSTUVWXYZ", count));
                }

                // اگر حروف کوچک انتخاب شدند
                if (chkLower.Checked)
                {
                    int count = int.Parse(txtLower.Text);
                    password.Append(GetRandomChars("abcdefghijklmnopqrstuvwxyz", count));
                }

                // اگر عدد انتخاب شد
                if (chkNumbers.Checked)
                {
                    int count = int.Parse(txtNumbers.Text);
                    password.Append(GetRandomChars("0123456789", count));
                }

                // در آخر پسورد را به صورت تصادفی جابجا کنیم
                string finalPassword = new string(password.ToString().OrderBy(c => rnd.Next()).ToArray());
                txtResult.Text = finalPassword;
            }
            catch
            {
                MessageBox.Show("لطفا اعداد معتبر وارد کنید");
            }
        }

        private string GetRandomChars(string chars, int count)
        {
            StringBuilder sb = new StringBuilder();
            for (int i = 0; i < count; i++)
            {
                sb.Append(chars[rnd.Next(chars.Length)]);
            }
            return sb.ToString();
        }

        private void btnCopy_Click(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(txtResult.Text))
                Clipboard.SetText(txtResult.Text);
        }

        private void btnCopy_Click_1(object sender, EventArgs e)
        {
            Clipboard.SetText(txtResult.Text.Trim());
            MessageBox.Show("Password copied");
        }
    }
}
