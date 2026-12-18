# Hướng dẫn sử dụng website Mộc An

## 1. Website dùng để làm gì?

- Khách xem các sản phẩm nội thất, danh mục và giá niêm yết.
- Website không có giỏ hàng hoặc nút đặt mua. Khách cần mua hàng vui lòng gọi hotline **0901 234 567**.
- Quản trị viên đăng nhập để quản lý sản phẩm, giá, trạng thái hiển thị và danh mục.

## 2. Chuẩn bị lần đầu

Cần cài đặt .NET 10 SDK và MySQL Server. Dự án mặc định kết nối MySQL ở `localhost:3306`, database `webnoithat`, tài khoản `root`.

### Cấu hình thông tin riêng trên máy

Không ghi mật khẩu thật vào `appsettings.json`. Mở PowerShell tại thư mục dự án `WebNoiThat` rồi lưu cấu hình vào .NET User Secrets:

```powershell
dotnet user-secrets set "ConnectionStrings:DefaultConnection" "Server=localhost;Port=3306;Database=webnoithat;User ID=root;Password=MAT_KHAU_MYSQL;"
dotnet user-secrets set "Admin:Username" "admin"
dotnet user-secrets set "Admin:Password" "MAT_KHAU_ADMIN_MOI"
```

Thay `MAT_KHAU_MYSQL` và `MAT_KHAU_ADMIN_MOI` bằng giá trị của bạn. Nếu MySQL dùng cổng khác `3306`, sửa `Port` theo cấu hình máy chủ.

Đảm bảo dịch vụ MySQL đang chạy. Trên Windows có thể mở PowerShell bằng quyền Administrator và chạy:

```powershell
Start-Service MySQL80
```

Tài khoản MySQL cần quyền tạo database. Khi ứng dụng chạy lần đầu, chương trình tạo database/schema cần thiết và thêm một số danh mục cùng sản phẩm mẫu nếu danh mục chưa có dữ liệu.

## 3. Chạy website

Trong Visual Studio, mở `WebNoiThat.slnx`, chọn profile `https` rồi nhấn **F5**. Hoặc chạy từ thư mục dự án:

```powershell
dotnet run
```

Profile mẫu dùng `https://localhost:7295` và `http://localhost:5073`. Nếu đổi cổng, dùng địa chỉ được Visual Studio hoặc `dotnet run` hiển thị.

## 4. Hướng dẫn khách hàng

1. Mở trang chủ để xem sản phẩm.
2. Chọn danh mục để lọc sản phẩm.
3. Xem giá niêm yết ở thẻ sản phẩm.
4. Gọi **0901 234 567** để được tư vấn và đặt mua.

Website không nhận thanh toán và không tạo đơn hàng trực tuyến.

## 5. Hướng dẫn quản trị

### Đăng nhập

Mở `/Admin/Login` trên cùng địa chỉ website. Đăng nhập bằng tên và mật khẩu đã lưu trong User Secrets (`Admin:Username`, `Admin:Password`). Sau khi đăng nhập, trang quản trị nằm ở `/Admin`.

### Quản lý sản phẩm

- Chọn **Sản phẩm** để xem danh sách.
- Chọn **Thêm sản phẩm** để nhập tên, danh mục, giá VNĐ, mô tả và đường dẫn ảnh công khai.
- Chọn **Sửa** để cập nhật thông tin.
- Tắt **Hiển thị sản phẩm trên website** để ẩn sản phẩm mà không xóa khỏi database.
- Chọn **Xóa** để xóa vĩnh viễn sản phẩm.
- Dùng ô tìm kiếm và bộ lọc danh mục/trạng thái để thu hẹp danh sách.

### Quản lý danh mục

- Chọn **Danh mục** để thêm hoặc xem danh mục.
- Chỉ xóa được danh mục chưa có sản phẩm. Muốn xóa danh mục đang dùng, hãy chuyển sản phẩm sang danh mục khác hoặc xóa chúng trước.

### Đăng xuất

Chọn **Đăng xuất** ở góc trên bên phải trang quản trị. Phiên đăng nhập tự hết hạn sau 8 giờ.

## 6. Đưa mã nguồn lên Git

File `.gitignore` ở thư mục solution loại trừ file build, `.vs`, file cấu hình phát triển cục bộ và log. User Secrets được lưu ngoài thư mục source code.

Trước khi commit, kiểm tra:

```powershell
git status
git add .
git commit -m "Initial commit"
git remote add origin https://github.com/your-account/your-repository.git
git push -u origin main
```

Thay URL mẫu bằng địa chỉ repository của bạn. Thư mục hiện đã được khởi tạo Git và dùng nhánh `main`; chưa có remote nên cần thêm URL repository trước khi push.

Không commit mật khẩu thật, connection string có mật khẩu, hoặc file cấu hình local. `.gitignore` không tự xóa file đã được Git theo dõi từ trước; nếu file nhạy cảm đã từng được push, hãy đổi mật khẩu đó.

## 7. Lỗi thường gặp

- **Unable to connect / connection refused**: MySQL chưa chạy hoặc địa chỉ/cổng trong `ConnectionStrings:DefaultConnection` chưa đúng.
- **Access denied**: sai tài khoản/mật khẩu MySQL hoặc tài khoản chưa có quyền tạo database.
- **Đăng nhập admin không được**: kiểm tra `Admin:Username` và `Admin:Password`; sau khi đổi User Secrets, hãy dừng rồi chạy lại website.
- **Ảnh không hiện**: kiểm tra `ImageUrl` có phải URL ảnh truy cập công khai hay không.
