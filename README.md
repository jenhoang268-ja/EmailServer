
<h1 align="center">📧 EMAIL SERVER APPLICATION</h1>

<p align="center">
  <em>Ứng dụng C# Windows Forms gửi email qua Gmail SMTP Server, hỗ trợ tiếng Việt và tệp đính kèm.</em>
</p>

<p align="center">
  <a href="https://learn.microsoft.com/vi-vn/dotnet/csharp/">
    <img src="https://img.shields.io/badge/C%23-239120?style=for-the-badge&logo=c-sharp&logoColor=white" alt="C#" />
  </a>
  <a href="https://dotnet.microsoft.com/">
    <img src="https://img.shields.io/badge/.NET-512BD4?style=for-the-badge&logo=dotnet&logoColor=white" alt=".NET" />
  </a>
  <a href="https://learn.microsoft.com/vi-vn/dotnet/desktop/winforms/">
    <img src="https://img.shields.io/badge/Windows_Forms-0078D4?style=for-the-badge&logo=windows&logoColor=white" alt="Windows Forms" />
  </a>
  <a href="https://github.com/jstedfast/MailKit">
    <img src="https://img.shields.io/badge/MailKit-00897B?style=for-the-badge" alt="MailKit" />
  </a>
  <a href="https://github.com/jstedfast/MimeKit">
    <img src="https://img.shields.io/badge/MimeKit-0097A7?style=for-the-badge" alt="MimeKit" />
  </a>
  <a href="https://mail.google.com/">
    <img src="https://img.shields.io/badge/Gmail-EA4335?style=for-the-badge&logo=gmail&logoColor=white" alt="Gmail" />
  </a>
  <a href="https://git-scm.com/">
    <img src="https://img.shields.io/badge/Git-F05032?style=for-the-badge&logo=git&logoColor=white" alt="Git" />
  </a>
  <a href="https://github.com/">
    <img src="https://img.shields.io/badge/GitHub-181717?style=for-the-badge&logo=github&logoColor=white" alt="GitHub" />
  </a>
</p>

---

## 👩‍💻 Thông tin sinh viên

| Nội dung | Thông tin |
| :--- | :--- |
| **Họ và tên** | Trương Vũ Hoàng Ngân |
| **MSSV** | 25521185 |
| **Môn học** | Lập trình mạng căn bản |
| **Bài thực hành** | Truyền thông với Email Server |

---

## 📖 Giới thiệu

Ứng dụng Email Server Application được xây dựng bằng ngôn ngữ C# trên nền tảng Windows Forms, sử dụng thư viện MailKit và MimeKit để gửi email thông qua Gmail SMTP Server.

Chương trình hỗ trợ gửi email có tiêu đề và nội dung tiếng Việt, lựa chọn tệp đính kèm, xác thực tài khoản Gmail bằng App Password và bảo mật kết nối thông qua STARTTLS.

<p align="center">
<img width="755" height="588" alt="ảnh nền" src="https://github.com/user-attachments/assets/b574ccf5-4dbc-4bae-8b55-f55b06d7435c" />
</p>

Các chức năng chính:

- 📧 Gửi email thông qua tài khoản Gmail.
- 🇻🇳 Hỗ trợ tiêu đề và nội dung tiếng Việt.
- 📎 Lựa chọn và gửi tệp đính kèm.
- 🔑 Xác thực tài khoản bằng Gmail App Password.
- 👁️ Hiện hoặc ẩn mật khẩu trên giao diện.
- 🔐 Bảo mật kết nối bằng STARTTLS.
- 📋 Ghi nhật ký giao thức SMTP.
- ✅ Hiển thị kết quả gửi email và thông báo lỗi.

---

## 🛠️ Công nghệ và công cụ

| Thành phần | Công nghệ sử dụng |
| :--- | :--- |
| **Ngôn ngữ lập trình** | C# |
| **Nền tảng** | .NET |
| **Giao diện** | Windows Forms |
| **Môi trường phát triển** | Visual Studio trên Windows |
| **Giao thức truyền thư** | SMTP |
| **Bảo mật kết nối** | TLS / STARTTLS |
| **Thư viện gửi email** | `MailKit` |
| **Xử lý nội dung email** | `MimeKit` |
| **Xử lý tệp đính kèm** | `System.IO` |
| **Xử lý giao diện** | `System.Drawing` |
| **Nhật ký giao thức** | `ProtocolLogger` |
| **Quản lý phiên bản** | Git và GitHub |

---

## ⚙️ Cấu hình Gmail SMTP Server

| Thông số | Giá trị |
| :--- | :--- |
| **SMTP Server** | `smtp.gmail.com` |
| **Port** | `587` |
| **Security** | STARTTLS |
| **Authentication** | Gmail App Password |
| **Character Encoding** | UTF-8 thông qua MIME |
| **Timeout** | `30000` ms |

Chương trình sử dụng cổng 587 kết hợp với STARTTLS để thiết lập kết nối bảo mật trước khi xác thực và gửi email.

---

## 🔑 Tạo Gmail App Password

Để gửi email thông qua Gmail SMTP Server, cần sử dụng mật khẩu ứng dụng thay cho mật khẩu đăng nhập tài khoản Google thông thường.

### 1. Bật xác minh hai bước

- Truy cập [Google Account Security](https://myaccount.google.com/security).
- Đăng nhập tài khoản Google.
- Bật chức năng **2-Step Verification**.

### 2. Tạo App Password

1. Truy cập [Google App Passwords](https://myaccount.google.com/apppasswords).
2. Nhập tên ứng dụng, ví dụ `EmailServerApp`.
3. Nhấn **Create**.
4. Lưu mật khẩu ứng dụng gồm 16 ký tự.
5. Sử dụng App Password để xác thực trên chương trình.

> [!IMPORTANT]
> - Không sử dụng mật khẩu đăng nhập Gmail thông thường.
> - Nhập App Password gốc vào ứng dụng, không chuyển sang Base64.

---

## 📚 NỘI DUNG THỰC HÀNH

### 📧 Gửi email có tiếng Việt và tệp đính kèm

#### 🎯 Nội dung thực hành

- Xây dựng chương trình gửi email có giao diện Windows Forms.
- Gửi email bằng tài khoản Gmail.
- Hỗ trợ tiêu đề và nội dung tiếng Việt.
- Cho phép lựa chọn và gửi tệp đính kèm.
- Xác thực bằng App Password.
- Sử dụng STARTTLS để bảo mật đường truyền.
- Ghi nhật ký giao thức SMTP.
- Xử lý lỗi phát sinh trong quá trình gửi email.

#### 🛠️ Các chức năng chính

- **Email người gửi:** Nhập địa chỉ Gmail sử dụng để gửi thư.
- **App Password:** Nhập mật khẩu ứng dụng để xác thực tài khoản.
- **Hiện mật khẩu:** Cho phép hiện hoặc ẩn mật khẩu bằng CheckBox.
- **Email người nhận:** Nhập địa chỉ email nhận thư.
- **Tiêu đề:** Nhập tiêu đề email có hỗ trợ tiếng Việt.
- **Nội dung:** Nhập nội dung email bằng RichTextBox.
- **Chọn tệp:** Sử dụng OpenFileDialog để lựa chọn tệp đính kèm.
- **Gửi email:** Kết nối, xác thực và gửi thư qua Gmail SMTP Server.
- **Ghi nhật ký:** Lưu quá trình trao đổi giao thức SMTP vào `smtp.log`.
- **Thông báo trạng thái:** Hiển thị kết quả gửi thư hoặc lỗi phát sinh.
- **Thoát:** Đóng cửa sổ chương trình.

#### 📋 Quy trình hoạt động

```text
Nhập thông tin email
          ↓
Chọn tệp đính kèm
          ↓
Kiểm tra dữ liệu đầu vào
          ↓
Tạo email bằng MimeMessage
          ↓
Xử lý nội dung và tệp bằng MIME
          ↓
Kết nối Gmail SMTP Server
          ↓
Thiết lập STARTTLS
          ↓
Xác thực bằng App Password
          ↓
Gửi email
          ↓
Ghi nhận kết quả
          ↓
Ngắt kết nối SMTP
          ↓
Hiển thị thông báo
```

#### ✅ Điều kiện dữ liệu

| Thông tin | Điều kiện |
| :--- | :--- |
| Email người gửi | Không được để trống và phải là địa chỉ hợp lệ |
| App Password | Mật khẩu ứng dụng hợp lệ của tài khoản Google |
| Email người nhận | Không được để trống và phải là địa chỉ hợp lệ |
| Tiêu đề | Không được để trống |
| Nội dung | Không được để trống |
| Tệp đính kèm | Phải chọn một tệp tồn tại và có quyền truy cập |
| Kết nối mạng | Có khả năng kết nối đến Gmail SMTP Server |

#### ▶️ Hướng dẫn sử dụng

**1. Nhập thông tin email**

- Mở chương trình Email Application.
- Nhập Gmail người gửi.
- Nhập App Password của tài khoản Gmail.
- Nhập email người nhận.
- Nhập tiêu đề email.
- Nhập nội dung email bằng tiếng Việt.

<p align="center">
<img width="754" height="588" alt="Ảnh chạy thử" src="https://github.com/user-attachments/assets/fa464e58-3323-4b26-8f8e-4fa5a5125ac1" />
</p>

**2. Hiện hoặc ẩn mật khẩu**

- Tích chọn **Hiện mật khẩu** để kiểm tra App Password đã nhập.
- Bỏ tích để che lại mật khẩu.
- Mặc định mật khẩu được ẩn khi mở chương trình.

**3. Chọn tệp đính kèm**

- Nhấn nút **Chọn tệp**.
- Lựa chọn tệp cần gửi từ máy tính.
- Nhấn **Open** để xác nhận.
- Kiểm tra đường dẫn tệp được hiển thị trên giao diện.

**4. Gửi email**

- Kiểm tra lại toàn bộ thông tin.
- Nhấn nút **GỬI EMAIL**.
- Chương trình kết nối đến Gmail SMTP Server.
- Thiết lập STARTTLS và xác thực tài khoản.
- Gửi email có tiếng Việt và tệp đính kèm.
- Kiểm tra thông báo kết quả trên giao diện.

**5. Kiểm tra email nhận được**

- Đăng nhập tài khoản Gmail của người nhận.
- Mở email vừa gửi.
- Kiểm tra tiêu đề và nội dung tiếng Việt.
- Kiểm tra tệp đính kèm.
- Tải xuống và mở tệp để kiểm tra nội dung.

**6. Thoát chương trình**

Nhấn nút **Thoát** để đóng cửa sổ Email Application.

> [!NOTE]
> - Chương trình hỗ trợ gửi một tệp đính kèm trong mỗi lần gửi.
> - MimeKit tự động xử lý nội dung tiếng Việt theo chuẩn MIME.
> - Nút GỬI EMAIL được vô hiệu hóa trong quá trình gửi để hạn chế gửi lặp.
> - Nếu xảy ra lỗi, chương trình sẽ hiển thị thông báo tương ứng.
> - Việc máy chủ chấp nhận email không đồng nghĩa với thư đã được chuyển phát đến hộp thư người nhận.

---

## 📋 Nhật ký giao thức SMTP

Chương trình sử dụng `ProtocolLogger` của MailKit để ghi lại quá trình truyền thông giữa Client và Gmail SMTP Server.

Nhật ký được lưu trong tệp `smtp.log` tại thư mục chứa chương trình thực thi, thường nằm trong `bin/Debug/` và thư mục framework tương ứng.

### Các lệnh và mã phản hồi SMTP

| Lệnh hoặc mã phản hồi | Ý nghĩa |
| :--- | :--- |
| `220` | Máy chủ sẵn sàng |
| `EHLO` | Giới thiệu Client và truy vấn khả năng của Server |
| `STARTTLS` | Nâng cấp kết nối lên TLS |
| `AUTH` | Xác thực tài khoản Gmail |
| `235` | Xác thực thành công |
| `MAIL FROM` | Khai báo người gửi |
| `RCPT TO` | Khai báo người nhận |
| `DATA` | Yêu cầu truyền nội dung email |
| `354` | Cho phép truyền nội dung |
| `250` sau DATA | Máy chủ đã chấp nhận email |
| `QUIT` | Kết thúc phiên SMTP |
| `221` | Máy chủ xác nhận đóng kết nối |

> [!IMPORTANT]
> - Nhật ký SMTP có thể chứa địa chỉ email, nội dung thư và dữ liệu tệp đính kèm.

---

## 🧩 Xử lý lỗi thường gặp

| Lỗi | Cách khắc phục |
| :--- | :--- |
| Project hiển thị `not found` | Kiểm tra tệp `.csproj` và cấu trúc solution |
| Không tìm thấy MailKit | Restore NuGet Packages |
| `535 Authentication failed` | Kiểm tra địa chỉ Gmail và App Password |
| `SMTP server unexpectedly disconnected` | Kiểm tra kết nối mạng, nhật ký SMTP và thông tin xác thực |
| Không kết nối được máy chủ | Kiểm tra Internet và cổng SMTP 587 |
| Không tìm thấy tệp đính kèm | Chọn lại tệp hợp lệ |
| Không hiển thị ảnh nền | Kiểm tra thư mục Resources và tệp `.resx` |

Có thể kiểm tra kết nối đến Gmail SMTP Server bằng PowerShell:

```powershell
Test-NetConnection smtp.gmail.com -Port 587
```

---

## 📁 Cấu trúc mã nguồn

```text
EmailServerApp/
├── .gitignore
├── README.md
├── EmailServerApp.slnx
└── EmailServerApp/
    ├── EmailServerApp.csproj
    ├── EmailApplication.cs
    ├── EmailApplication.Designer.cs
    ├── EmailApplication.resx
    ├── Program.cs
    ├── Properties/
    │   └── Resources.resx
    └── Resources/
        └── Ảnh nền giao diện
```

| Tệp | Chức năng |
| :--- | :--- |
| `EmailServerApp.slnx` | Solution của Visual Studio |
| `EmailServerApp.csproj` | Cấu hình project và thư viện |
| `EmailApplication.cs` | Xử lý chức năng gửi email |
| `EmailApplication.Designer.cs` | Khởi tạo các thành phần giao diện |
| `EmailApplication.resx` | Lưu trữ tài nguyên của Form |
| `Program.cs` | Điểm bắt đầu thực thi chương trình |
| `.gitignore` | Loại trừ các tệp không cần thiết |
| `README.md` | Tài liệu hướng dẫn sử dụng |

---

## 🔐 Bảo mật thông tin

- Không lưu App Password trực tiếp trong mã nguồn.
- Không đưa mật khẩu hoặc chuỗi Base64 của mật khẩu lên GitHub.
- Sử dụng STARTTLS để bảo mật kết nối SMTP.
- Mặc định che mật khẩu trên giao diện.
- Không công bố nhật ký SMTP chưa được kiểm tra.
- Thu hồi App Password nếu thông tin xác thực bị lộ.

---

<p align="center">
  <b>TRUYỀN THÔNG VỚI EMAIL SERVER – LẬP TRÌNH MẠNG CĂN BẢN</b>
  <br>
  <em>Trương Vũ Hoàng Ngân · 25521185</em>
</p>
