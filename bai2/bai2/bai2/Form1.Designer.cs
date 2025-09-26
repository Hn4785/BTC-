namespace bai2
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            btnKetQua = new Button();
            label1 = new Label();
            txtHoTen = new TextBox();
            groupBox1 = new GroupBox();
            radHoaThuong = new RadioButton();
            radThuong = new RadioButton();
            radHoa = new RadioButton();
            textBox1 = new TextBox();
            btnXoa = new Button();
            groupBox1.SuspendLayout();
            SuspendLayout();
            // 
            // btnKetQua
            // 
            btnKetQua.Location = new Point(74, 286);
            btnKetQua.Margin = new Padding(4, 3, 4, 3);
            btnKetQua.Name = "btnKetQua";
            btnKetQua.Size = new Size(129, 32);
            btnKetQua.TabIndex = 0;
            btnKetQua.Text = "Ket Qua";
            btnKetQua.UseVisualStyleBackColor = true;
            btnKetQua.Click += btnKetQua_Click_1;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(74, 57);
            label1.Margin = new Padding(4, 0, 4, 0);
            label1.Name = "label1";
            label1.Size = new Size(118, 22);
            label1.TabIndex = 1;
            label1.Text = "Nhap van ban";
            label1.Click += label1_Click;
            // 
            // txtHoTen
            // 
            txtHoTen.Location = new Point(252, 54);
            txtHoTen.Margin = new Padding(4, 3, 4, 3);
            txtHoTen.Name = "txtHoTen";
            txtHoTen.Size = new Size(438, 30);
            txtHoTen.TabIndex = 2;
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(radHoaThuong);
            groupBox1.Controls.Add(radThuong);
            groupBox1.Controls.Add(radHoa);
            groupBox1.Location = new Point(74, 122);
            groupBox1.Margin = new Padding(4, 3, 4, 3);
            groupBox1.Name = "groupBox1";
            groupBox1.Padding = new Padding(4, 3, 4, 3);
            groupBox1.Size = new Size(502, 138);
            groupBox1.TabIndex = 3;
            groupBox1.TabStop = false;
            groupBox1.Text = "Chon kieu chu";
            groupBox1.Enter += groupBox1_Enter;
            // 
            // radHoaThuong
            // 
            radHoaThuong.AutoSize = true;
            radHoaThuong.Location = new Point(18, 95);
            radHoaThuong.Margin = new Padding(4, 3, 4, 3);
            radHoaThuong.Name = "radHoaThuong";
            radHoaThuong.Size = new Size(137, 26);
            radHoaThuong.TabIndex = 2;
            radHoaThuong.TabStop = true;
            radHoaThuong.Text = "Chu Hoa Dau";
            radHoaThuong.UseVisualStyleBackColor = true;
            radHoaThuong.CheckedChanged += radHoaThuong_CheckedChanged;
            // 
            // radThuong
            // 
            radThuong.AutoSize = true;
            radThuong.Location = new Point(18, 62);
            radThuong.Margin = new Padding(4, 3, 4, 3);
            radThuong.Name = "radThuong";
            radThuong.Size = new Size(114, 26);
            radThuong.TabIndex = 1;
            radThuong.TabStop = true;
            radThuong.Text = "chu thuong";
            radThuong.UseVisualStyleBackColor = true;
            radThuong.CheckedChanged += radioButton1_CheckedChanged;
            // 
            // radHoa
            // 
            radHoa.AutoSize = true;
            radHoa.Location = new Point(18, 29);
            radHoa.Margin = new Padding(4, 3, 4, 3);
            radHoa.Name = "radHoa";
            radHoa.Size = new Size(143, 26);
            radHoa.TabIndex = 0;
            radHoa.TabStop = true;
            radHoa.Text = "CHU IN HOA";
            radHoa.UseVisualStyleBackColor = true;
            radHoa.CheckedChanged += radHoa_CheckedChanged;
            // 
            // textBox1
            // 
            textBox1.Location = new Point(252, 288);
            textBox1.Margin = new Padding(4, 3, 4, 3);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(438, 30);
            textBox1.TabIndex = 4;
            // 
            // btnXoa
            // 
            btnXoa.Location = new Point(606, 140);
            btnXoa.Margin = new Padding(4, 3, 4, 3);
            btnXoa.Name = "btnXoa";
            btnXoa.Size = new Size(85, 103);
            btnXoa.TabIndex = 5;
            btnXoa.Text = "Xoa";
            btnXoa.UseVisualStyleBackColor = true;
            btnXoa.Click += btnXoa_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(11F, 22F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1100, 495);
            Controls.Add(btnXoa);
            Controls.Add(textBox1);
            Controls.Add(groupBox1);
            Controls.Add(txtHoTen);
            Controls.Add(label1);
            Controls.Add(btnKetQua);
            Font = new Font("Times New Roman", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            Margin = new Padding(4, 3, 4, 3);
            Name = "Form1";
            Text = "Doi kieu chu";
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnKetQua;
        private Label label1;
        private TextBox txtHoTen;
        private GroupBox groupBox1;
        private RadioButton radHoaThuong;
        private RadioButton radThuong;
        private RadioButton radHoa;
        private TextBox textBox1;
        private Button btnXoa;
    }
}
