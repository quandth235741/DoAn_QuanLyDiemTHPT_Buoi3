namespace QuanLyDiemTHPT
{
    partial class frmBangDiemChiTiet
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            label1 = new System.Windows.Forms.Label();
            dataGridView1 = new System.Windows.Forms.DataGridView();
            cboHocKy = new System.Windows.Forms.ComboBox();
            label3 = new System.Windows.Forms.Label();
            cboDSLop = new System.Windows.Forms.ComboBox();
            label2 = new System.Windows.Forms.Label();
            btnSua = new System.Windows.Forms.Button();
            btnThoat = new System.Windows.Forms.Button();
            btnTaiLai = new System.Windows.Forms.Button();
            btnHuy = new System.Windows.Forms.Button();
            btnXoa = new System.Windows.Forms.Button();
            btnThem = new System.Windows.Forms.Button();
            label4 = new System.Windows.Forms.Label();
            contextMenuStrip1 = new System.Windows.Forms.ContextMenuStrip(components);
            textBox1 = new System.Windows.Forms.TextBox();
            label5 = new System.Windows.Forms.Label();
            label6 = new System.Windows.Forms.Label();
            label7 = new System.Windows.Forms.Label();
            label8 = new System.Windows.Forms.Label();
            label9 = new System.Windows.Forms.Label();
            comboBox1 = new System.Windows.Forms.ComboBox();
            contextMenuStrip2 = new System.Windows.Forms.ContextMenuStrip(components);
            textBox2 = new System.Windows.Forms.TextBox();
            textBox3 = new System.Windows.Forms.TextBox();
            textBox4 = new System.Windows.Forms.TextBox();
            textBox5 = new System.Windows.Forms.TextBox();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 163);
            label1.ForeColor = System.Drawing.SystemColors.MenuHighlight;
            label1.Location = new System.Drawing.Point(493, 22);
            label1.Name = "label1";
            label1.Size = new System.Drawing.Size(362, 45);
            label1.TabIndex = 1;
            label1.Text = "BẢNG ĐIỂM CÁ NHÂN";
            // 
            // dataGridView1
            // 
            dataGridView1.BackgroundColor = System.Drawing.SystemColors.ControlLightLight;
            dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Location = new System.Drawing.Point(57, 121);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.RowHeadersWidth = 62;
            dataGridView1.Size = new System.Drawing.Size(1234, 434);
            dataGridView1.TabIndex = 2;
            // 
            // cboHocKy
            // 
            cboHocKy.FormattingEnabled = true;
            cboHocKy.Location = new System.Drawing.Point(363, 84);
            cboHocKy.Name = "cboHocKy";
            cboHocKy.Size = new System.Drawing.Size(120, 33);
            cboHocKy.TabIndex = 8;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.BackColor = System.Drawing.Color.Transparent;
            label3.Location = new System.Drawing.Point(292, 88);
            label3.Name = "label3";
            label3.Size = new System.Drawing.Size(71, 25);
            label3.TabIndex = 7;
            label3.Text = "Học kỳ:";
            // 
            // cboDSLop
            // 
            cboDSLop.FormattingEnabled = true;
            cboDSLop.Location = new System.Drawing.Point(144, 84);
            cboDSLop.Name = "cboDSLop";
            cboDSLop.Size = new System.Drawing.Size(120, 33);
            cboDSLop.TabIndex = 6;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.BackColor = System.Drawing.Color.Transparent;
            label2.Location = new System.Drawing.Point(55, 87);
            label2.Name = "label2";
            label2.Size = new System.Drawing.Size(89, 25);
            label2.TabIndex = 5;
            label2.Text = "Chọn lớp:";
            // 
            // btnSua
            // 
            btnSua.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            btnSua.Location = new System.Drawing.Point(510, 676);
            btnSua.Name = "btnSua";
            btnSua.Size = new System.Drawing.Size(126, 48);
            btnSua.TabIndex = 156;
            btnSua.Text = "Sửa";
            btnSua.UseVisualStyleBackColor = true;
            btnSua.Click += btnSua_Click;
            // 
            // btnThoat
            // 
            btnThoat.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            btnThoat.Location = new System.Drawing.Point(1158, 676);
            btnThoat.Name = "btnThoat";
            btnThoat.Size = new System.Drawing.Size(126, 48);
            btnThoat.TabIndex = 154;
            btnThoat.Text = "Thoát";
            btnThoat.UseVisualStyleBackColor = true;
            // 
            // btnTaiLai
            // 
            btnTaiLai.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            btnTaiLai.Location = new System.Drawing.Point(938, 676);
            btnTaiLai.Name = "btnTaiLai";
            btnTaiLai.Size = new System.Drawing.Size(126, 48);
            btnTaiLai.TabIndex = 153;
            btnTaiLai.Text = "Tải lại";
            btnTaiLai.UseVisualStyleBackColor = true;
            // 
            // btnHuy
            // 
            btnHuy.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            btnHuy.Location = new System.Drawing.Point(724, 676);
            btnHuy.Name = "btnHuy";
            btnHuy.Size = new System.Drawing.Size(126, 48);
            btnHuy.TabIndex = 152;
            btnHuy.Text = "Hủy";
            btnHuy.UseVisualStyleBackColor = true;
            // 
            // btnXoa
            // 
            btnXoa.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            btnXoa.Location = new System.Drawing.Point(296, 676);
            btnXoa.Name = "btnXoa";
            btnXoa.Size = new System.Drawing.Size(126, 48);
            btnXoa.TabIndex = 151;
            btnXoa.Text = "Xóa";
            btnXoa.UseVisualStyleBackColor = true;
            // 
            // btnThem
            // 
            btnThem.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            btnThem.Location = new System.Drawing.Point(65, 676);
            btnThem.Name = "btnThem";
            btnThem.Size = new System.Drawing.Size(126, 48);
            btnThem.TabIndex = 150;
            btnThem.Text = "Thêm";
            btnThem.UseVisualStyleBackColor = true;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new System.Drawing.Point(992, 90);
            label4.Name = "label4";
            label4.Size = new System.Drawing.Size(93, 25);
            label4.TabIndex = 157;
            label4.Text = "Họ và tên:";
            // 
            // contextMenuStrip1
            // 
            contextMenuStrip1.ImageScalingSize = new System.Drawing.Size(24, 24);
            contextMenuStrip1.Name = "contextMenuStrip1";
            contextMenuStrip1.Size = new System.Drawing.Size(61, 4);
            // 
            // textBox1
            // 
            textBox1.Location = new System.Drawing.Point(1091, 87);
            textBox1.Name = "textBox1";
            textBox1.Size = new System.Drawing.Size(200, 31);
            textBox1.TabIndex = 159;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new System.Drawing.Point(81, 597);
            label5.Name = "label5";
            label5.Size = new System.Drawing.Size(87, 25);
            label5.TabIndex = 160;
            label5.Text = "Môn học:";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new System.Drawing.Point(386, 597);
            label6.Name = "label6";
            label6.Size = new System.Drawing.Size(113, 25);
            label6.TabIndex = 161;
            label6.Text = "Điểm miệng:";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new System.Drawing.Point(649, 597);
            label7.Name = "label7";
            label7.Size = new System.Drawing.Size(71, 25);
            label7.TabIndex = 162;
            label7.Text = "KT 15p:";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new System.Drawing.Point(870, 597);
            label8.Name = "label8";
            label8.Size = new System.Drawing.Size(71, 25);
            label8.TabIndex = 163;
            label8.Text = "KT 45p:";
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Location = new System.Drawing.Point(1091, 597);
            label9.Name = "label9";
            label9.Size = new System.Drawing.Size(75, 25);
            label9.TabIndex = 164;
            label9.Text = "Cuối kỳ:";
            // 
            // comboBox1
            // 
            comboBox1.FormattingEnabled = true;
            comboBox1.Location = new System.Drawing.Point(174, 594);
            comboBox1.Name = "comboBox1";
            comboBox1.Size = new System.Drawing.Size(154, 33);
            comboBox1.TabIndex = 165;
            // 
            // contextMenuStrip2
            // 
            contextMenuStrip2.ImageScalingSize = new System.Drawing.Size(24, 24);
            contextMenuStrip2.Name = "contextMenuStrip2";
            contextMenuStrip2.Size = new System.Drawing.Size(61, 4);
            // 
            // textBox2
            // 
            textBox2.Location = new System.Drawing.Point(501, 594);
            textBox2.Name = "textBox2";
            textBox2.Size = new System.Drawing.Size(107, 31);
            textBox2.TabIndex = 167;
            // 
            // textBox3
            // 
            textBox3.Location = new System.Drawing.Point(726, 596);
            textBox3.Name = "textBox3";
            textBox3.Size = new System.Drawing.Size(107, 31);
            textBox3.TabIndex = 168;
            // 
            // textBox4
            // 
            textBox4.Location = new System.Drawing.Point(940, 597);
            textBox4.Name = "textBox4";
            textBox4.Size = new System.Drawing.Size(107, 31);
            textBox4.TabIndex = 169;
            // 
            // textBox5
            // 
            textBox5.Location = new System.Drawing.Point(1160, 596);
            textBox5.Name = "textBox5";
            textBox5.Size = new System.Drawing.Size(107, 31);
            textBox5.TabIndex = 170;
            // 
            // frmBangDiemChiTiet
            // 
            AutoScaleDimensions = new System.Drawing.SizeF(10F, 25F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            BackColor = System.Drawing.Color.Gainsboro;
            ClientSize = new System.Drawing.Size(1349, 758);
            Controls.Add(textBox5);
            Controls.Add(textBox4);
            Controls.Add(textBox3);
            Controls.Add(textBox2);
            Controls.Add(comboBox1);
            Controls.Add(label9);
            Controls.Add(label8);
            Controls.Add(label7);
            Controls.Add(label6);
            Controls.Add(label5);
            Controls.Add(textBox1);
            Controls.Add(label4);
            Controls.Add(btnSua);
            Controls.Add(btnThoat);
            Controls.Add(btnTaiLai);
            Controls.Add(btnHuy);
            Controls.Add(btnXoa);
            Controls.Add(btnThem);
            Controls.Add(cboHocKy);
            Controls.Add(label3);
            Controls.Add(cboDSLop);
            Controls.Add(label2);
            Controls.Add(dataGridView1);
            Controls.Add(label1);
            Name = "frmBangDiemChiTiet";
            Text = "frmBangDiemChiTiet";
            Load += frmBangDiemChiTiet_Load;
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.ComboBox cboHocKy;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.ComboBox cboDSLop;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Button btnSua;
        private System.Windows.Forms.Button btnThoat;
        private System.Windows.Forms.Button btnTaiLai;
        private System.Windows.Forms.Button btnHuy;
        private System.Windows.Forms.Button btnXoa;
        private System.Windows.Forms.Button btnThem;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.ContextMenuStrip contextMenuStrip1;
        private System.Windows.Forms.TextBox textBox1;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.ComboBox comboBox1;
        private System.Windows.Forms.ContextMenuStrip contextMenuStrip2;
        private System.Windows.Forms.TextBox textBox2;
        private System.Windows.Forms.TextBox textBox3;
        private System.Windows.Forms.TextBox textBox4;
        private System.Windows.Forms.TextBox textBox5;
    }
}