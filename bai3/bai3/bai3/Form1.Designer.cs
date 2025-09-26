namespace bai3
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
            cboso = new ComboBox();
            groupBox1 = new GroupBox();
            btnCapNhat = new Button();
            txtNhapso = new TextBox();
            groupBox2 = new GroupBox();
            lstUocSo = new ListBox();
            btnTongUoc = new Button();
            btnDemUocChan = new Button();
            btnDemUocNguyenTo = new Button();
            btnThoat = new Button();
            groupBox1.SuspendLayout();
            groupBox2.SuspendLayout();
            SuspendLayout();
            // 
            // cboso
            // 
            cboso.FormattingEnabled = true;
            cboso.Location = new Point(19, 86);
            cboso.Name = "cboso";
            cboso.Size = new Size(225, 28);
            cboso.TabIndex = 1;
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(btnCapNhat);
            groupBox1.Controls.Add(txtNhapso);
            groupBox1.Controls.Add(cboso);
            groupBox1.Location = new Point(41, 45);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(250, 125);
            groupBox1.TabIndex = 3;
            groupBox1.TabStop = false;
            groupBox1.Text = "Nhap so";
            groupBox1.Enter += groupBox1_Enter;
            // 
            // btnCapNhat
            // 
            btnCapNhat.Location = new Point(150, 39);
            btnCapNhat.Name = "btnCapNhat";
            btnCapNhat.Size = new Size(94, 29);
            btnCapNhat.TabIndex = 4;
            btnCapNhat.Text = "Cap Nhat";
            btnCapNhat.UseVisualStyleBackColor = true;
            btnCapNhat.Click += btnCapNhat_Click;
            // 
            // txtNhapso
            // 
            txtNhapso.Location = new Point(19, 41);
            txtNhapso.Name = "txtNhapso";
            txtNhapso.Size = new Size(125, 27);
            txtNhapso.TabIndex = 0;
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(lstUocSo);
            groupBox2.Location = new Point(350, 45);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(250, 125);
            groupBox2.TabIndex = 4;
            groupBox2.TabStop = false;
            groupBox2.Text = "Danh sach cac uoc so";
            // 
            // lstUocSo
            // 
            lstUocSo.FormattingEnabled = true;
            lstUocSo.Location = new Point(16, 30);
            lstUocSo.Name = "lstUocSo";
            lstUocSo.Size = new Size(150, 84);
            lstUocSo.TabIndex = 0;
            lstUocSo.SelectedIndexChanged += lstUocSo_SelectedIndexChanged;
            // 
            // btnTongUoc
            // 
            btnTongUoc.Location = new Point(358, 185);
            btnTongUoc.Name = "btnTongUoc";
            btnTongUoc.Size = new Size(188, 29);
            btnTongUoc.TabIndex = 5;
            btnTongUoc.Text = "Tong cac uoc so";
            btnTongUoc.UseVisualStyleBackColor = true;
            btnTongUoc.Click += btnTongUoc_Click;
            // 
            // btnDemUocChan
            // 
            btnDemUocChan.Location = new Point(358, 234);
            btnDemUocChan.Name = "btnDemUocChan";
            btnDemUocChan.Size = new Size(188, 29);
            btnDemUocChan.TabIndex = 6;
            btnDemUocChan.Text = "So luong cac uoc so chan";
            btnDemUocChan.UseVisualStyleBackColor = true;
            btnDemUocChan.Click += btnDemUocChan_Click;
            // 
            // btnDemUocNguyenTo
            // 
            btnDemUocNguyenTo.Location = new Point(358, 283);
            btnDemUocNguyenTo.Name = "btnDemUocNguyenTo";
            btnDemUocNguyenTo.Size = new Size(188, 29);
            btnDemUocNguyenTo.TabIndex = 7;
            btnDemUocNguyenTo.Text = "So luong cac uoc so nguyen to";
            btnDemUocNguyenTo.UseVisualStyleBackColor = true;
            btnDemUocNguyenTo.Click += btnDemUocNguyenTo_Click;
            // 
            // btnThoat
            // 
            btnThoat.Location = new Point(197, 292);
            btnThoat.Name = "btnThoat";
            btnThoat.Size = new Size(94, 29);
            btnThoat.TabIndex = 8;
            btnThoat.Text = "Thoat";
            btnThoat.UseVisualStyleBackColor = true;
            btnThoat.Click += btnThoat_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btnThoat);
            Controls.Add(btnDemUocNguyenTo);
            Controls.Add(btnDemUocChan);
            Controls.Add(btnTongUoc);
            Controls.Add(groupBox2);
            Controls.Add(groupBox1);
            Name = "Form1";
            Text = "Combobox";
            Load += Form1_Load;
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            groupBox2.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion
        private ComboBox cboso;
        private GroupBox groupBox1;
        private Button btnCapNhat;
        private TextBox txtNhapso;
        private GroupBox groupBox2;
        private ListBox lstUocSo;
        private Button btnTongUoc;
        private Button btnDemUocChan;
        private Button btnDemUocNguyenTo;
        private Button btnThoat;
    }
}
