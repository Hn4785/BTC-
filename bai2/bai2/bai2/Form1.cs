namespace bai2
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void radioButton1_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void btnKetQua_Click(object sender, EventArgs e)
        {
            string hoten = this.txtHoTen.Text.Trim;
            if (this radThuong.Checked == true)
                    txt.KetQua.Text = hoten.ToLower();
            if (this radHoa.Checked == true)
                    txt.KetQua.Text = hoten.ToUpper();)
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            txtHoTen.Clear();
            txtKetQua.Clear();
            radThuong.Checked = true;
            txtHoTen.Focus();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }

        private void radHoa_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void radHoaThuong_CheckedChanged(object sender, EventArgs e)
        {

        }

       
    }
}
