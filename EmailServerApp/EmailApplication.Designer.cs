namespace EmailServerApp
{
    partial class EmailApplication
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
            btnSend = new Button();
            lblEmail = new Label();
            lblEmailSend = new Label();
            lblPassword = new Label();
            lblEmailReceive = new Label();
            lblTD = new Label();
            lblND = new Label();
            lblTDK = new Label();
            lblStatus = new Label();
            txtSender = new TextBox();
            txtPassword = new TextBox();
            txtReceiver = new TextBox();
            txtSubject = new TextBox();
            txtAttachment = new TextBox();
            btnChooseFile = new Button();
            rtbContent = new RichTextBox();
            btnExit = new Button();
            openFileDialog1 = new OpenFileDialog();
            chkShowPassword = new CheckBox();
            SuspendLayout();
            // 
            // btnSend
            // 
            btnSend.BackColor = Color.FromArgb(14, 79, 109);
            btnSend.Font = new Font("Times New Roman", 13F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnSend.ForeColor = Color.White;
            btnSend.Location = new Point(296, 594);
            btnSend.Margin = new Padding(4, 3, 4, 3);
            btnSend.Name = "btnSend";
            btnSend.Size = new Size(206, 72);
            btnSend.TabIndex = 0;
            btnSend.Text = "GỬI EMAIL";
            btnSend.UseVisualStyleBackColor = false;
            btnSend.Click += btnSend_Click;
            // 
            // lblEmail
            // 
            lblEmail.AutoSize = true;
            lblEmail.BackColor = Color.Transparent;
            lblEmail.Font = new Font("Times New Roman", 16F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblEmail.ForeColor = Color.FromArgb(18, 59, 93);
            lblEmail.Location = new Point(296, 27);
            lblEmail.Name = "lblEmail";
            lblEmail.Size = new Size(383, 36);
            lblEmail.TabIndex = 1;
            lblEmail.Text = "GỬI EMAIL QUA GMAIL";
            // 
            // lblEmailSend
            // 
            lblEmailSend.AutoSize = true;
            lblEmailSend.BackColor = Color.Transparent;
            lblEmailSend.ForeColor = Color.FromArgb(31, 47, 58);
            lblEmailSend.Location = new Point(42, 92);
            lblEmailSend.Name = "lblEmailSend";
            lblEmailSend.Size = new Size(165, 27);
            lblEmailSend.TabIndex = 2;
            lblEmailSend.Text = "Email người gửi";
            // 
            // lblPassword
            // 
            lblPassword.AutoSize = true;
            lblPassword.BackColor = Color.Transparent;
            lblPassword.ForeColor = Color.FromArgb(31, 47, 58);
            lblPassword.Location = new Point(42, 145);
            lblPassword.Name = "lblPassword";
            lblPassword.Size = new Size(151, 27);
            lblPassword.TabIndex = 3;
            lblPassword.Text = "App Password";
            // 
            // lblEmailReceive
            // 
            lblEmailReceive.AutoSize = true;
            lblEmailReceive.BackColor = Color.Transparent;
            lblEmailReceive.ForeColor = Color.FromArgb(31, 47, 58);
            lblEmailReceive.Location = new Point(42, 240);
            lblEmailReceive.Name = "lblEmailReceive";
            lblEmailReceive.Size = new Size(182, 27);
            lblEmailReceive.TabIndex = 4;
            lblEmailReceive.Text = "Email người nhận";
            // 
            // lblTD
            // 
            lblTD.AutoSize = true;
            lblTD.BackColor = Color.Transparent;
            lblTD.ForeColor = Color.FromArgb(31, 47, 58);
            lblTD.Location = new Point(42, 295);
            lblTD.Name = "lblTD";
            lblTD.Size = new Size(83, 27);
            lblTD.TabIndex = 5;
            lblTD.Text = "Tiêu đề";
            // 
            // lblND
            // 
            lblND.AutoSize = true;
            lblND.BackColor = Color.Transparent;
            lblND.ForeColor = Color.FromArgb(31, 47, 58);
            lblND.Location = new Point(42, 363);
            lblND.Name = "lblND";
            lblND.Size = new Size(100, 27);
            lblND.TabIndex = 6;
            lblND.Text = "Nội dung";
            // 
            // lblTDK
            // 
            lblTDK.AutoSize = true;
            lblTDK.BackColor = Color.Transparent;
            lblTDK.ForeColor = Color.FromArgb(31, 47, 58);
            lblTDK.Location = new Point(42, 546);
            lblTDK.Name = "lblTDK";
            lblTDK.Size = new Size(150, 27);
            lblTDK.TabIndex = 7;
            lblTDK.Text = "Tệp đính kèm ";
            // 
            // lblStatus
            // 
            lblStatus.AutoSize = true;
            lblStatus.BackColor = Color.Transparent;
            lblStatus.Font = new Font("Times New Roman", 11F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblStatus.ForeColor = Color.FromArgb(31, 47, 58);
            lblStatus.Location = new Point(42, 679);
            lblStatus.Name = "lblStatus";
            lblStatus.Size = new Size(247, 25);
            lblStatus.TabIndex = 8;
            lblStatus.Text = "Trạng thái: Chưa gửi email";
            // 
            // txtSender
            // 
            txtSender.Font = new Font("Times New Roman", 14F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtSender.Location = new Point(237, 84);
            txtSender.Name = "txtSender";
            txtSender.Size = new Size(721, 40);
            txtSender.TabIndex = 9;
            // 
            // txtPassword
            // 
            txtPassword.Font = new Font("Times New Roman", 14F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtPassword.Location = new Point(237, 137);
            txtPassword.MaxLength = 50;
            txtPassword.Name = "txtPassword";
            txtPassword.Size = new Size(721, 40);
            txtPassword.TabIndex = 10;
            txtPassword.UseSystemPasswordChar = true;
            // 
            // txtReceiver
            // 
            txtReceiver.Font = new Font("Times New Roman", 14F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtReceiver.Location = new Point(237, 232);
            txtReceiver.Name = "txtReceiver";
            txtReceiver.Size = new Size(721, 40);
            txtReceiver.TabIndex = 11;
            // 
            // txtSubject
            // 
            txtSubject.Font = new Font("Times New Roman", 14F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtSubject.Location = new Point(237, 287);
            txtSubject.Multiline = true;
            txtSubject.Name = "txtSubject";
            txtSubject.ScrollBars = ScrollBars.Vertical;
            txtSubject.Size = new Size(721, 54);
            txtSubject.TabIndex = 12;
            // 
            // txtAttachment
            // 
            txtAttachment.Font = new Font("Times New Roman", 14F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtAttachment.Location = new Point(237, 538);
            txtAttachment.Name = "txtAttachment";
            txtAttachment.ReadOnly = true;
            txtAttachment.Size = new Size(596, 40);
            txtAttachment.TabIndex = 13;
            // 
            // btnChooseFile
            // 
            btnChooseFile.BackColor = Color.FromArgb(95, 168, 199);
            btnChooseFile.ForeColor = Color.White;
            btnChooseFile.Location = new Point(840, 532);
            btnChooseFile.Margin = new Padding(4, 3, 4, 3);
            btnChooseFile.Name = "btnChooseFile";
            btnChooseFile.Size = new Size(118, 54);
            btnChooseFile.TabIndex = 14;
            btnChooseFile.Text = "Chọn tệp";
            btnChooseFile.UseVisualStyleBackColor = false;
            btnChooseFile.Click += btnChooseFile_Click;
            // 
            // rtbContent
            // 
            rtbContent.Location = new Point(237, 360);
            rtbContent.Name = "rtbContent";
            rtbContent.Size = new Size(721, 155);
            rtbContent.TabIndex = 15;
            rtbContent.Text = "";
            // 
            // btnExit
            // 
            btnExit.BackColor = Color.FromArgb(138, 166, 184);
            btnExit.ForeColor = Color.White;
            btnExit.Location = new Point(525, 594);
            btnExit.Margin = new Padding(4, 3, 4, 3);
            btnExit.Name = "btnExit";
            btnExit.Size = new Size(129, 72);
            btnExit.TabIndex = 16;
            btnExit.Text = "Thoát";
            btnExit.UseVisualStyleBackColor = false;
            btnExit.Click += btnExit_Click;
            // 
            // openFileDialog1
            // 
            openFileDialog1.FileName = "openFileDialog1";
            // 
            // chkShowPassword
            // 
            chkShowPassword.AutoSize = true;
            chkShowPassword.BackColor = Color.Transparent;
            chkShowPassword.Cursor = Cursors.Hand;
            chkShowPassword.ForeColor = Color.FromArgb(31, 47, 58);
            chkShowPassword.Location = new Point(237, 183);
            chkShowPassword.Name = "chkShowPassword";
            chkShowPassword.Size = new Size(179, 31);
            chkShowPassword.TabIndex = 17;
            chkShowPassword.Text = "Hiện mật khẩu";
            chkShowPassword.UseVisualStyleBackColor = false;
            chkShowPassword.CheckedChanged += chkShowPassword_CheckedChanged;
            // 
            // EmailApplication
            // 
            AutoScaleDimensions = new SizeF(13F, 27F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = Properties.Resources.Anh_nen_EMAIL_SERVER;
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(982, 723);
            Controls.Add(chkShowPassword);
            Controls.Add(btnExit);
            Controls.Add(rtbContent);
            Controls.Add(btnChooseFile);
            Controls.Add(txtAttachment);
            Controls.Add(txtSubject);
            Controls.Add(txtReceiver);
            Controls.Add(txtPassword);
            Controls.Add(txtSender);
            Controls.Add(lblStatus);
            Controls.Add(lblTDK);
            Controls.Add(lblND);
            Controls.Add(lblTD);
            Controls.Add(lblEmailReceive);
            Controls.Add(lblPassword);
            Controls.Add(lblEmailSend);
            Controls.Add(lblEmail);
            Controls.Add(btnSend);
            Font = new Font("Times New Roman", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            Margin = new Padding(4, 3, 4, 3);
            Name = "EmailApplication";
            Text = "Email Application";
            Load += EmailApplication_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnSend;
        private Label lblEmail;
        private Label lblEmailSend;
        private Label lblPassword;
        private Label lblEmailReceive;
        private Label lblTD;
        private Label lblND;
        private Label lblTDK;
        private Label lblStatus;
        private TextBox txtSender;
        private TextBox txtPassword;
        private TextBox txtReceiver;
        private TextBox txtSubject;
        private TextBox txtAttachment;
        private Button btnChooseFile;
        private RichTextBox rtbContent;
        private Button btnExit;
        private OpenFileDialog openFileDialog1;
        private CheckBox chkShowPassword;
    }
}
