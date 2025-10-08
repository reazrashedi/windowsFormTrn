namespace TerminalInquiry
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
            groupBox1 = new GroupBox();
            txtPass = new TextBox();
            txtUserName = new TextBox();
            label2 = new Label();
            label1 = new Label();
            groupBox2 = new GroupBox();
            txtDriverName = new TextBox();
            label5 = new Label();
            btnDriverInquiry = new Button();
            txtDriverNationalCode = new TextBox();
            label4 = new Label();
            groupBox3 = new GroupBox();
            btnInquiryVehicle = new Button();
            txtVehicle = new TextBox();
            label3 = new Label();
            txtPlaq = new TextBox();
            lblPlaq = new Label();
            groupBox1.SuspendLayout();
            groupBox2.SuspendLayout();
            groupBox3.SuspendLayout();
            SuspendLayout();
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(txtPass);
            groupBox1.Controls.Add(txtUserName);
            groupBox1.Controls.Add(label2);
            groupBox1.Controls.Add(label1);
            groupBox1.Location = new Point(12, 11);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(776, 89);
            groupBox1.TabIndex = 0;
            groupBox1.TabStop = false;
            groupBox1.Text = "اطلاعات اولیه وب سرویس";
            // 
            // txtPass
            // 
            txtPass.Location = new Point(178, 36);
            txtPass.Name = "txtPass";
            txtPass.Size = new Size(178, 22);
            txtPass.TabIndex = 3;
            // 
            // txtUserName
            // 
            txtUserName.Location = new Point(521, 36);
            txtUserName.Name = "txtUserName";
            txtUserName.Size = new Size(178, 22);
            txtUserName.TabIndex = 2;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(362, 39);
            label2.Name = "label2";
            label2.Size = new Size(54, 14);
            label2.TabIndex = 1;
            label2.Text = "رمز عبور :";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(705, 39);
            label1.Name = "label1";
            label1.Size = new Size(65, 14);
            label1.TabIndex = 0;
            label1.Text = "نام کاربری :";
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(txtDriverName);
            groupBox2.Controls.Add(label5);
            groupBox2.Controls.Add(btnDriverInquiry);
            groupBox2.Controls.Add(txtDriverNationalCode);
            groupBox2.Controls.Add(label4);
            groupBox2.Location = new Point(12, 106);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(776, 89);
            groupBox2.TabIndex = 1;
            groupBox2.TabStop = false;
            groupBox2.Text = "استعلام راننده";
            // 
            // txtDriverName
            // 
            txtDriverName.Enabled = false;
            txtDriverName.Location = new Point(43, 35);
            txtDriverName.Name = "txtDriverName";
            txtDriverName.Size = new Size(178, 22);
            txtDriverName.TabIndex = 5;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(227, 38);
            label5.Name = "label5";
            label5.Size = new Size(60, 14);
            label5.TabIndex = 4;
            label5.Text = "نام راننده :";
            // 
            // btnDriverInquiry
            // 
            btnDriverInquiry.Location = new Point(319, 35);
            btnDriverInquiry.Name = "btnDriverInquiry";
            btnDriverInquiry.Size = new Size(165, 23);
            btnDriverInquiry.TabIndex = 3;
            btnDriverInquiry.Text = "استعلام راننده";
            btnDriverInquiry.UseVisualStyleBackColor = true;
            btnDriverInquiry.Click += btnDriverInquiry_Click;
            // 
            // txtDriverNationalCode
            // 
            txtDriverNationalCode.Location = new Point(490, 35);
            txtDriverNationalCode.Name = "txtDriverNationalCode";
            txtDriverNationalCode.Size = new Size(178, 22);
            txtDriverNationalCode.TabIndex = 2;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(674, 39);
            label4.Name = "label4";
            label4.Size = new Size(54, 14);
            label4.TabIndex = 0;
            label4.Text = "کد ملی :";
            // 
            // groupBox3
            // 
            groupBox3.Controls.Add(txtPlaq);
            groupBox3.Controls.Add(lblPlaq);
            groupBox3.Controls.Add(btnInquiryVehicle);
            groupBox3.Controls.Add(txtVehicle);
            groupBox3.Controls.Add(label3);
            groupBox3.Location = new Point(12, 201);
            groupBox3.Name = "groupBox3";
            groupBox3.Size = new Size(776, 89);
            groupBox3.TabIndex = 2;
            groupBox3.TabStop = false;
            groupBox3.Text = "استعلام راننده";
            // 
            // btnInquiryVehicle
            // 
            btnInquiryVehicle.Location = new Point(319, 36);
            btnInquiryVehicle.Name = "btnInquiryVehicle";
            btnInquiryVehicle.Size = new Size(165, 23);
            btnInquiryVehicle.TabIndex = 3;
            btnInquiryVehicle.Text = "استعلام کامیون";
            btnInquiryVehicle.UseVisualStyleBackColor = true;
            btnInquiryVehicle.Click += btnInquiryVehicle_Click;
            // 
            // txtVehicle
            // 
            txtVehicle.Location = new Point(490, 36);
            txtVehicle.Name = "txtVehicle";
            txtVehicle.Size = new Size(178, 22);
            txtVehicle.TabIndex = 2;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(674, 40);
            label3.Name = "label3";
            label3.Size = new Size(95, 14);
            label3.TabIndex = 0;
            label3.Text = "شماره هوشمند :";
            // 
            // txtPlaq
            // 
            txtPlaq.Enabled = false;
            txtPlaq.Location = new Point(43, 32);
            txtPlaq.Name = "txtPlaq";
            txtPlaq.Size = new Size(178, 22);
            txtPlaq.TabIndex = 7;
            // 
            // lblPlaq
            // 
            lblPlaq.AutoSize = true;
            lblPlaq.Location = new Point(227, 35);
            lblPlaq.Name = "lblPlaq";
            lblPlaq.Size = new Size(38, 14);
            lblPlaq.TabIndex = 6;
            lblPlaq.Text = "پلاک :";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 14F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 420);
            Controls.Add(groupBox3);
            Controls.Add(groupBox2);
            Controls.Add(groupBox1);
            Font = new Font("Tahoma", 9F, FontStyle.Regular, GraphicsUnit.Point);
            Name = "Form1";
            RightToLeft = RightToLeft.Yes;
            Text = "استعلام";
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            groupBox2.ResumeLayout(false);
            groupBox2.PerformLayout();
            groupBox3.ResumeLayout(false);
            groupBox3.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private GroupBox groupBox1;
        private TextBox txtPass;
        private TextBox txtUserName;
        private Label label2;
        private Label label1;
        private GroupBox groupBox2;
        private Button btnDriverInquiry;
        private TextBox txtDriverNationalCode;
        private Label label4;
        private GroupBox groupBox3;
        private Button btnInquiryVehicle;
        private TextBox txtVehicle;
        private Label label3;
        private Label label5;
        private TextBox txtDriverName;
        private TextBox txtPlaq;
        private Label lblPlaq;
    }
}
