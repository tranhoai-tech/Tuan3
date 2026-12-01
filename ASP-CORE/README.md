# Website bán phim trực tuyến – ASP.NET Core MVC

**Sinh viên:** Trần Thị Hoài – MSSV 31241027889
**Môn:** Phát triển ứng dụng TMĐT (UEH)
**Website triển khai:** `http://<site-name>.somee.com` *(cập nhật URL thật, hoặc ghi rõ lý do nếu chưa triển khai)*

## 1. Mục tiêu
Xây dựng website thương mại điện tử cơ bản bán phim: xem danh sách sản phẩm, thêm vào giỏ hàng, thanh toán (checkout) và gửi email xác nhận đơn hàng.

## 2. Công nghệ
- ASP.NET Core MVC (.NET 10), C#
- Entity Framework Core 10 + SQL Server (hosting Somee)
- ASP.NET Core Identity (đăng ký / đăng nhập)
- Bootstrap 5, Razor Views
- Session (giỏ hàng), SMTP Gmail (gửi email, dùng App Password)

## 3. Chức năng
- Quản lý sản phẩm (Movies): xem, thêm, sửa, xóa
- Quản lý thể loại (Genres): xem, thêm, sửa, xóa
- Upload và hiển thị hình ảnh sản phẩm (có ảnh mặc định `no-image.jpg`)
- Giỏ hàng lưu trong Session: thêm, xóa, tính tổng tiền
- Checkout: nhập thông tin giao hàng, lưu đơn hàng vào CSDL, gửi email xác nhận
- Đăng ký / đăng nhập tài khoản (Identity)

## 4. Cấu trúc thư mục
```
ASP-CORE/
├── README.md
├── .gitignore
├── SourceCode/
│   └── 31241027889_TranThiHoai/
│       ├── Controllers/      (Movies, Genres, Home)
│       ├── Models/           (Movie, Genre, HoaDon, ChiTietHoaDon, ShippingDetail)
│       ├── Views/            (Movies, Genres, Shared, Home)
│       ├── Data/             (ApplicationDbContext, MovieSeeder)
│       ├── Migrations/
│       ├── Validation/       (GenreAttribute, CheckDateGreaterThanTodayAttribute)
│       ├── Extension/        (SessionExtensions, EmailServiceNew)
│       ├── wwwroot/          (css, js, images)
│       ├── Program.cs
│       ├── appsettings.example.json   (file cấu hình mẫu)
│       └── 31241027889_TranThiHoai.csproj
└── Report/
    ├── BaiTap_CaNhan_ASP_CORE_LMS.docx
    └── images/               (ảnh minh chứng)
```

## 5. Cấu hình cơ sở dữ liệu
File `appsettings.json` **không** được đưa lên GitHub vì chứa mật khẩu. Cách tạo file này trên máy mới:

1. Vào thư mục `SourceCode/31241027889_TranThiHoai`.
2. Sao chép file mẫu:
   - macOS/Linux: `cp appsettings.example.json appsettings.json`
   - Windows: `copy appsettings.example.json appsettings.json`
3. Mở `appsettings.json`, thay các giá trị `<DB>`, `<LOGIN>`, `<MAT_KHAU>` bằng thông tin CSDL SQL Server (Somee) của bạn. Chuỗi kết nối phải có `TrustServerCertificate=True`.
4. (Tùy chọn) Điền `Email:Address` và `Email:AppPassword` (App Password của Gmail) để gửi email xác nhận đơn hàng.

Có thể dùng User Secrets thay cho `appsettings.json`:
```bash
dotnet user-secrets set "ConnectionStrings:DefaultConnection" "<chuoi-ket-noi>"
dotnet user-secrets set "Email:Address" "your@gmail.com"
dotnet user-secrets set "Email:AppPassword" "<app-password>"
```

## 6. Cách chạy ứng dụng
Yêu cầu: [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0).

```bash
cd SourceCode/31241027889_TranThiHoai
dotnet restore                      # khôi phục package
dotnet tool install --global dotnet-ef --version 10.0.*   # nếu chưa có
dotnet ef database update           # tạo bảng trên CSDL đã cấu hình
dotnet run --launch-profile https   # chạy web
```
Mở địa chỉ hiện ở dòng `Now listening on: https://localhost:xxxx` trong terminal. Trang chủ mặc định là danh sách phim (`/Movies`).

> Cần tạo ít nhất 1 thể loại (Genre) trước khi thêm phim. Khi khởi động, ứng dụng tự thêm một số phim mẫu nếu đã có thể loại phù hợp.

## 7. Triển khai
```bash
dotnet publish -c Release -o ./publish
```
Nén toàn bộ nội dung thư mục `publish` thành `publish.zip` rồi upload lên File manager của Somee (thư mục `publish` không được đưa lên GitHub).
