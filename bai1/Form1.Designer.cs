namespace bai1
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
            label1 = new Label();
            txtUser = new TextBox();
            label2 = new Label();
            txtPass = new TextBox();
            btnDangNhap = new Button();
            btnDung = new Button();
            chkNho = new CheckBox();
            btnXoa = new Button();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(37, 38);
            label1.Name = "label1";
            label1.Size = new Size(107, 20);
            label1.TabIndex = 0;
            label1.Text = "Ten dang nhap";
            label1.Click += label1_Click;
            // 
            // txtUser
            // 
            txtUser.BackColor = SystemColors.HotTrack;
            txtUser.ForeColor = SystemColors.Control;
            txtUser.Location = new Point(162, 31);
            txtUser.Name = "txtUser";
            txtUser.Size = new Size(287, 27);
            txtUser.TabIndex = 1;
            txtUser.TextChanged += txtN_TextChanged;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(37, 99);
            label2.Name = "label2";
            label2.Size = new Size(70, 20);
            label2.TabIndex = 2;
            label2.Text = "Mat khau";
            label2.Click += label2_Click;
            // 
            // txtPass
            // 
            txtPass.BackColor = Color.FromArgb(192, 255, 255);
            txtPass.Location = new Point(162, 96);
            txtPass.Name = "txtPass";
            txtPass.PasswordChar = '*';
            txtPass.Size = new Size(287, 27);
            txtPass.TabIndex = 3;
            // 
            // btnDangNhap
            // 
            btnDangNhap.Location = new Point(79, 177);
            btnDangNhap.Name = "btnDangNhap";
            btnDangNhap.Size = new Size(94, 29);
            btnDangNhap.TabIndex = 4;
            btnDangNhap.Text = "Dang nhap";
            btnDangNhap.UseVisualStyleBackColor = true;
            btnDangNhap.Click += btnTinh_Click;
            // 
            // btnDung
            // 
            btnDung.Location = new Point(327, 177);
            btnDung.Name = "btnDung";
            btnDung.Size = new Size(94, 29);
            btnDung.TabIndex = 5;
            btnDung.Text = "Dung";
            btnDung.UseVisualStyleBackColor = true;
            btnDung.Click += btnThoat_Click;
            // 
            // chkNho
            // 
            chkNho.AutoSize = true;
            chkNho.Location = new Point(58, 135);
            chkNho.Name = "chkNho";
            chkNho.Size = new Size(82, 24);
            chkNho.TabIndex = 6;
            chkNho.Text = "Ghi nho";
            chkNho.UseVisualStyleBackColor = true;
            // 
            // btnXoa
            // 
            btnXoa.Location = new Point(201, 177);
            btnXoa.Name = "btnXoa";
            btnXoa.Size = new Size(94, 29);
            btnXoa.TabIndex = 7;
            btnXoa.Text = "Xoa";
            btnXoa.UseVisualStyleBackColor = true;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(483, 237);
            Controls.Add(btnXoa);
            Controls.Add(chkNho);
            Controls.Add(btnDung);
            Controls.Add(btnDangNhap);
            Controls.Add(txtPass);
            Controls.Add(label2);
            Controls.Add(txtUser);
            Controls.Add(label1);
            Name = "Form1";
            Text = "Form Dang Nhap";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private TextBox txtUser;
        private Label label2;
        private TextBox txtPass;
        private Button btnDangNhap;
        private Button btnDung;
        private CheckBox chkNho;
        private Button btnXoa;
    }
}
