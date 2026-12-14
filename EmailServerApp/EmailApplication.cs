using System;
using System.IO;
using System.Windows.Forms;

using MailKit;
using MailKit.Net.Smtp;
using MailKit.Security;

using MimeKit;

namespace EmailServerApp
{
    public partial class EmailApplication : Form
    {
        private string attachmentPath = "";
        public EmailApplication()
        {
            InitializeComponent();
        }

        private void EmailApplication_Load(object sender, EventArgs e)
        {

        }

        private void btnChooseFile_Click(object sender, EventArgs e)
        {
            openFileDialog1.Title = "Chọn tệp đính kèm";

            openFileDialog1.Filter = "Tất cả tệp (*.*)|*.*";

            openFileDialog1.Multiselect = false;

            if (openFileDialog1.ShowDialog() == DialogResult.OK)
            {
                attachmentPath = openFileDialog1.FileName;

                txtAttachment.Text = attachmentPath;

                lblStatus.Text = "Đã chọn tệp: " + Path.GetFileName(attachmentPath);
            }
        }

        private async void btnSend_Click(object sender, EventArgs e)
        {
            string emailSender = txtSender.Text.Trim();

            string password = txtPassword.Text.Replace(" ", "");

            string emailReceiver = txtReceiver.Text.Trim();

            string subject = txtSubject.Text.Trim();

            string content = rtbContent.Text;

            // Kiểm tra thông tin nhập
            if (string.IsNullOrWhiteSpace(emailSender) ||
                string.IsNullOrWhiteSpace(password) ||
                string.IsNullOrWhiteSpace(emailReceiver) ||
                string.IsNullOrWhiteSpace(subject) ||
                string.IsNullOrWhiteSpace(content))
            {
                MessageBox.Show(
                    "Vui lòng nhập đầy đủ thông tin!",
                    "Thông báo",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            // Kiểm tra tệp đính kèm
            if (string.IsNullOrWhiteSpace(attachmentPath)
                || !File.Exists(attachmentPath))
            {
                MessageBox.Show("Vui lòng chọn tệp đính kèm hợp lệ!");

                return;
            }

            // Không cho nhấn gửi liên tục
            btnSend.Enabled = false;

            lblStatus.Text = "Đang kết nối và gửi email...";

            bool accepted = false;

            try
            {
                var message = new MimeMessage();

                message.From.Add(MailboxAddress.Parse(emailSender));

                message.To.Add(MailboxAddress.Parse(emailReceiver));

                message.Subject = subject;

                message.Date = DateTimeOffset.Now;

                var builder = new BodyBuilder
                {
                    TextBody = content
                };

                builder.Attachments.Add(
                    attachmentPath);

                message.Body =
                    builder.ToMessageBody();

                string logPath = Path.Combine(
                    AppContext.BaseDirectory,
                    "smtp.log");

                using var logger =
                    new ProtocolLogger(logPath)
                    {
                        RedactSecrets = true
                    };

                using var client =
                    new SmtpClient(logger);

                client.Timeout = 30000;

                await client.ConnectAsync(
                    "smtp.gmail.com", 587, SecureSocketOptions.StartTls);

                await client.AuthenticateAsync(
                    emailSender, password);

                var response = await client.SendAsync(message);

                accepted = true;

                await client.DisconnectAsync(true);

                lblStatus.Text =
                    "Máy chủ đã chấp nhận email!";

                txtPassword.Clear();

                MessageBox.Show(
                    "Gửi email thành công!\n\n" +
                    "Phản hồi: " + response +
                    "\n\nNhật ký:\n" + logPath,
                    "Thành công",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                if (accepted)
                {
                    lblStatus.Text =
                        "Thư đã được chấp nhận, " +
                        "nhưng có lỗi khi đóng kết nối.";

                    MessageBox.Show(
                        lblStatus.Text + "\n" + ex.Message);
                }
                else
                {
                    lblStatus.Text =
                        "Chưa xác nhận gửi thành công!";

                    MessageBox.Show(
                        "Lỗi: " + ex.Message,
                        "Thông báo lỗi",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error);
                }
            }
            finally
            {
                btnSend.Enabled = true;
            }
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void chkShowPassword_CheckedChanged(object sender, EventArgs e)
        {
            if (chkShowPassword.Checked == true)
            {
                txtPassword.UseSystemPasswordChar = false;
            }
            else
            {
                txtPassword.UseSystemPasswordChar = true;
            }

        }
    }
}
