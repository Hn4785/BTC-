namespace bai1
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnDangNhap_Click(object sender, EventArgs e)
        {
            string message;
            message = "Ten dang nha: ";
            message += this.txtUser.Text;
            message += "\nMat khau: ";
            message += this.txtPass.Text;
            if (chkNho.Checked)
            {
                message += "\nNho mat khau";

            }
            MessageBox.Show(message, "Thong bao");
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            txtUser.Clear();
            txtPass.Clear();
            chkNho.Checked = false;
            txtUser.Focus();
        }
        private void btnDung_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}
