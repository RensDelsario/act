namespace Activity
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
            txtName = new TextBox();
            txtRate = new TextBox();
            btnShow = new Button();
            btnComp = new Button();
            asaasd = new Label();
            cbPosition = new ComboBox();
            txtSSS = new TextBox();
            txtTax = new TextBox();
            txtTotalDeduc = new TextBox();
            txtNetpay = new TextBox();
            txtDay = new TextBox();
            btnClear = new Button();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            label6 = new Label();
            label7 = new Label();
            lblDeduc = new Label();
            txtGross = new TextBox();
            label8 = new Label();
            label9 = new Label();
            SuspendLayout();
            // 
            // txtName
            // 
            txtName.Location = new Point(171, 37);
            txtName.Name = "txtName";
            txtName.Size = new Size(121, 23);
            txtName.TabIndex = 0;
            // 
            // txtRate
            // 
            txtRate.Location = new Point(171, 127);
            txtRate.Name = "txtRate";
            txtRate.Size = new Size(121, 23);
            txtRate.TabIndex = 1;
            // 
            // btnShow
            // 
            btnShow.BackColor = SystemColors.HotTrack;
            btnShow.Location = new Point(171, 98);
            btnShow.Name = "btnShow";
            btnShow.Size = new Size(121, 23);
            btnShow.TabIndex = 2;
            btnShow.Text = "Show Rate";
            btnShow.UseVisualStyleBackColor = false;
            btnShow.Click += btnShow_Click;
            // 
            // btnComp
            // 
            btnComp.BackColor = Color.FromArgb(0, 192, 0);
            btnComp.Location = new Point(103, 381);
            btnComp.Name = "btnComp";
            btnComp.Size = new Size(75, 23);
            btnComp.TabIndex = 3;
            btnComp.Text = "Compute";
            btnComp.UseVisualStyleBackColor = false;
            btnComp.Click += btnComp_Click;
            // 
            // asaasd
            // 
            asaasd.AutoSize = true;
            asaasd.Location = new Point(71, 45);
            asaasd.Name = "asaasd";
            asaasd.Size = new Size(94, 15);
            asaasd.TabIndex = 4;
            asaasd.Text = "Employee Name";
            // 
            // cbPosition
            // 
            cbPosition.FormattingEnabled = true;
            cbPosition.Items.AddRange(new object[] { "Agent", "Manager", "Supervisor" });
            cbPosition.Location = new Point(171, 66);
            cbPosition.Name = "cbPosition";
            cbPosition.Size = new Size(121, 23);
            cbPosition.TabIndex = 5;
            // 
            // txtSSS
            // 
            txtSSS.Location = new Point(171, 238);
            txtSSS.Name = "txtSSS";
            txtSSS.Size = new Size(121, 23);
            txtSSS.TabIndex = 6;
            // 
            // txtTax
            // 
            txtTax.Location = new Point(171, 265);
            txtTax.Name = "txtTax";
            txtTax.Size = new Size(121, 23);
            txtTax.TabIndex = 7;
            // 
            // txtTotalDeduc
            // 
            txtTotalDeduc.Location = new Point(171, 291);
            txtTotalDeduc.Name = "txtTotalDeduc";
            txtTotalDeduc.Size = new Size(121, 23);
            txtTotalDeduc.TabIndex = 8;
            // 
            // txtNetpay
            // 
            txtNetpay.Location = new Point(171, 320);
            txtNetpay.Name = "txtNetpay";
            txtNetpay.Size = new Size(121, 23);
            txtNetpay.TabIndex = 9;
            // 
            // txtDay
            // 
            txtDay.Location = new Point(171, 156);
            txtDay.Name = "txtDay";
            txtDay.Size = new Size(121, 23);
            txtDay.TabIndex = 10;
            // 
            // btnClear
            // 
            btnClear.BackColor = Color.FromArgb(192, 0, 0);
            btnClear.Location = new Point(217, 381);
            btnClear.Name = "btnClear";
            btnClear.Size = new Size(75, 23);
            btnClear.TabIndex = 11;
            btnClear.Text = "Clear";
            btnClear.UseVisualStyleBackColor = false;
            btnClear.Click += btnClear_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(71, 74);
            label1.Name = "label1";
            label1.Size = new Size(84, 15);
            label1.TabIndex = 12;
            label1.Text = "Select Position";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(71, 135);
            label2.Name = "label2";
            label2.Size = new Size(30, 15);
            label2.TabIndex = 13;
            label2.Text = "Rate";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(71, 164);
            label3.Name = "label3";
            label3.Size = new Size(40, 15);
            label3.TabIndex = 14;
            label3.Text = "Day/s:";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(71, 241);
            label4.Name = "label4";
            label4.Size = new Size(44, 15);
            label4.TabIndex = 15;
            label4.Text = "SSS 2%";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(72, 265);
            label5.Name = "label5";
            label5.Size = new Size(43, 15);
            label5.TabIndex = 16;
            label5.Text = "Tax 3%";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(71, 294);
            label6.Name = "label6";
            label6.Size = new Size(90, 15);
            label6.TabIndex = 17;
            label6.Text = "Total Deduxtion";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(71, 323);
            label7.Name = "label7";
            label7.Size = new Size(48, 15);
            label7.TabIndex = 18;
            label7.Text = "Net Pay";
            // 
            // lblDeduc
            // 
            lblDeduc.AutoSize = true;
            lblDeduc.ForeColor = Color.IndianRed;
            lblDeduc.Location = new Point(71, 191);
            lblDeduc.Name = "lblDeduc";
            lblDeduc.Size = new Size(62, 15);
            lblDeduc.TabIndex = 19;
            lblDeduc.Text = "Deduction";
            // 
            // txtGross
            // 
            txtGross.Location = new Point(171, 209);
            txtGross.Name = "txtGross";
            txtGross.Size = new Size(121, 23);
            txtGross.TabIndex = 20;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new Point(71, 217);
            label8.Name = "label8";
            label8.Size = new Size(60, 15);
            label8.TabIndex = 21;
            label8.Text = "Gross_Pay";
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Location = new Point(72, 426);
            label9.Name = "label9";
            label9.Size = new Size(208, 15);
            label9.TabIndex = 22;
            label9.Text = "Developed By: Lorens Duyag - ACT-1c";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.Highlight;
            ClientSize = new Size(497, 450);
            Controls.Add(label9);
            Controls.Add(label8);
            Controls.Add(txtGross);
            Controls.Add(lblDeduc);
            Controls.Add(label7);
            Controls.Add(label6);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(btnClear);
            Controls.Add(txtDay);
            Controls.Add(txtNetpay);
            Controls.Add(txtTotalDeduc);
            Controls.Add(txtTax);
            Controls.Add(txtSSS);
            Controls.Add(cbPosition);
            Controls.Add(asaasd);
            Controls.Add(btnComp);
            Controls.Add(btnShow);
            Controls.Add(txtRate);
            Controls.Add(txtName);
            Name = "Form1";
            Text = " ";
            Load += Form1_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtName;
        private TextBox txtRate;
        private Button btnShow;
        private Button btnComp;
        private Label asaasd;
        private ComboBox cbPosition;
        private TextBox txtSSS;
        private TextBox txtTax;
        private TextBox txtTotalDeduc;
        private TextBox txtNetpay;
        private TextBox txtDay;
        private Button btnClear;
        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
        private Label label6;
        private Label label7;
        private Label lblDeduc;
        private TextBox txtGross;
        private Label label8;
        private Label label9;
    }
}
