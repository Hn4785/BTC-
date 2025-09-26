using static System.Windows.Forms.VisualStyles.VisualStyleElement.ToolTip;

namespace bai3
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnCapNhat_Click(object sender, EventArgs e)
        {
            if (int.TryParse(txtSo.Text, out int so))
            {
                cboSo.Items.Add(so);
                txtSo.Clear();
                txtSo.Focus();
            }
            else
            {
                MessageBox.Show("Vui lòng nhập một số nguyên hợp lệ!");
                txtSo.Focus();
            }
        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }

        private void lstUocSo_SelectedIndexChanged(object sender, EventArgs e)
        {
            lstTinh.Items.Clear();
            int so = int.Parse(cboSo.SelectedItem.ToString());
            for (int i = 1; i <= so; i++)
            {
                if (so % i == 0)
                {
                    lstTinh.Items.Add(i);
                }
            }
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            txtSo.Clear();
            cboSo.Items.Clear();
            lstTinh.Items.Clear();
            txtSo.Focus();
        }

        private void btnTongUoc_Click(object sender, EventArgs e)
        {

        }

        private void btnDemUocChan_Click(object sender, EventArgs e)
        {

        }

        private void btnDemUocNguyenTo_Click(object sender, EventArgs e)
        {

        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
            this.Close();
            Application.Exit();
        }
    }
}
}
