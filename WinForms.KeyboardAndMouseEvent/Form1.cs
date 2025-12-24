using static System.Runtime.CompilerServices.RuntimeHelpers;

namespace WinForms.KeyboardAndMouseEvent
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            this.KeyPreview = true;
        }
        int step = 10;
        private void Form1_KeyDown(object sender, KeyEventArgs e)
        {
            // label1.Text = "คุณกดปุ่ม: " + e.KeyCode.ToString();
            //if (e.KeyCode == Keys.Escape)
            //{
            // Application.Exit();
            // }

            //if (e.Control && e.KeyCode == Keys.S)
            //{
            //    MessageBox.Show("Save");
            //}
            //else if (e.Control && e.KeyCode == Keys.O)
            //{
            //    MessageBox.Show("Open");
            //}
            //else if (e.Control && e.KeyCode == Keys.Q)
            //{
            //    Application.Exit();
            //}

            if (e.KeyCode == Keys.Up)
                label1.Top -= step;
            else if (e.KeyCode == Keys.Down)
                label1.Top += step;
            else if (e.KeyCode == Keys.Left)
                label1.Left -= step;
            else if (e.KeyCode == Keys.Right)
                label1.Left += step;
        }

        private void txtInput_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        private void txtcode_KeyPress(object sender, KeyPressEventArgs e)
        {
            e.KeyChar = char.ToUpper(e.KeyChar);

            if (txtcode.Text.Length >= 10 && !char.IsControl(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        private void textBox1_KeyPress(object sender, KeyPressEventArgs e)
        {
			TextBox tb = sender as TextBox;

			// จำกัดความยาวไม่เกิน 30 ตัวอักษร
			if (tb.Text.Length >= 30 && !char.IsControl(e.KeyChar))
			{
				e.Handled = true;
				return;
			}

			// อนุญาตเฉพาะตัวอักษร และปุ่มควบคุม (Backspace)
			if (!char.IsLetter(e.KeyChar) && !char.IsControl(e.KeyChar))
			{
				e.Handled = true;
			}
		}
    }
}
