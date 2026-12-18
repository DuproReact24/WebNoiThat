# Hướng dẫn sử dụng website Mộc An

## 1. Website dùng để làm gì?

- Khách xem các sản phẩm nội thất, danh mục và giá niêm yết.
- Website không có giỏ hàng hoặc nút đặt mua. Khách cần mua hàng vui lòng gọi hotline **0901 234 567**.
- Quản trị viên đăng nhập để quản lý sản phẩm, giá, trạng thái hiển thị và danh mục.

## 2. Cài Docker và chạy MySQL

Cài [Docker Desktop cho Windows](https://docs.docker.com/desktop/setup/install/windows-install/) rồi mở Docker Desktop, chờ trạng thái engine chạy. Docker Desktop có sẵn Docker Compose nên không cần cài Compose riêng. Dự án dùng image MySQL chính thức phiên bản `8.4`.

Mở PowerShell tại thư mục gốc repository `E:\WebNoiThat`:

```powershell
Copy-Item .env.example .env
notepad .env
```

Trong file `.env`, thay `MYSQL_ROOT_PASSWORD` và `MYSQL_PASSWORD` bằng mật khẩu riêng. Giữ database `webnoithat`, user `webnoithat_app`; `.env` đã được Git bỏ qua.

Khởi động MySQL container:

```powershell
docker compose up -d
docker compose ps
docker compose logs -f mysql
```

Lần đầu Docker cần tải image và khởi tạo database; đợi log báo MySQL sẵn sàng. Nhấn `Ctrl+C` để thoát theo dõi log, container vẫn chạy nền. Có thể mở MySQL client trong container để kiểm tra:

```powershell
docker compose exec mysql mysql -u webnoithat_app -p webnoithat
```

Nhập mật khẩu `MYSQL_PASSWORD` khi được hỏi; gõ `exit` để thoát client.

Compose mặc định mở cổng máy chủ `3306`. Nếu cổng đó đang bị MySQL cài trực tiếp trên Windows chiếm, đổi `MYSQL_PORT` trong `.env` thành `3307` và dùng cổng `3307` ở chuỗi kết nối bên dưới.

### Nối website với MySQL container

Không ghi mật khẩu thật vào `appsettings.json`. Tại PowerShell ở thư mục gốc repository, đặt chuỗi kết nối vào .NET User Secrets của dự án:

```powershell
dotnet user-secrets set --project .\WebNoiThat\WebNoiThat.csproj "ConnectionStrings:DefaultConnection" "Server=localhost;Port=3306;Database=webnoithat;User ID=webnoithat_app;Password=MAT_KHAU_APP_TRONG_ENV;"
dotnet user-secrets set --project .\WebNoiThat\WebNoiThat.csproj "Admin:Username" "admin"
dotnet user-secrets set --project .\WebNoiThat\WebNoiThat.csproj "Admin:Password" "MAT_KHAU_ADMIN_MOI"
```

Thay `MAT_KHAU_APP_TRONG_ENV` bằng đúng giá trị `MYSQL_PASSWORD` trong `.env`. Nếu đổi `MYSQL_PORT`, sửa `Port` trong lệnh kết nối cho khớp. Lần đầu website kết nối thành công, ứng dụng tự tạo bảng và thêm danh mục cùng sản phẩm mẫu nếu database chưa có danh mục.

MySQL image dùng named volume `mocan_mysql_data`, vì vậy dữ liệu còn lại sau khi dừng/xóa container. Dừng MySQL mà vẫn giữ dữ liệu bằng:

```powershell
docker compose down
```

Để chạy lại, dùng `docker compose up -d`. Không thêm `-v` vào lệnh `down` nếu muốn giữ database.

Các biến mật khẩu trong `.env` chỉ được dùng khi MySQL khởi tạo volume lần đầu. Nếu sửa mật khẩu sau đó, thông tin đăng nhập trong database cũ không tự đổi theo.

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

- **Unable to connect / connection refused**: Docker Desktop hoặc container MySQL chưa chạy. Kiểm tra bằng `docker compose ps`, khởi động lại bằng `docker compose up -d`, và xác nhận cổng trong User Secrets khớp với `MYSQL_PORT`.
- **Access denied**: sai tài khoản/mật khẩu MySQL hoặc tài khoản chưa có quyền tạo database.
- **Đăng nhập admin không được**: kiểm tra `Admin:Username` và `Admin:Password`; sau khi đổi User Secrets, hãy dừng rồi chạy lại website.
- **Ảnh không hiện**: kiểm tra `ImageUrl` có phải URL ảnh truy cập công khai hay không.
