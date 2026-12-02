# Nhom-G01-Ung-dung-quan-ly-thu-vien

Ứng dụng Quản Lý Thư Viện viết bằng **C# / Windows Forms** kết hợp **Entity Framework Core**, kiến trúc **3 tầng** và cơ sở dữ liệu **SQL Server** (kèm hỗ trợ CSDL InMemory khi chạy kiểm thử).

## 1. Điểm Nổi Bật

- **Giao diện Windows Forms trực quan**: Các màn hình thiết kế dạng Form có file `.Designer.cs`, dễ dàng mở và chỉnh sửa bằng trình thiết kế kéo-thả của Visual Studio.
- **Xác thực & Quản lý tài khoản an toàn**:
  - Mật khẩu lưu dưới dạng băm **PBKDF2-SHA256** kết hợp muối ngẫu nhiên (`Services/AuthService.cs`).
  - Thông báo lỗi chung khi sai tên đăng nhập hoặc mật khẩu để tránh lộ thông tin tài khoản tồn tại.
  - Hỗ trợ tự đăng ký tài khoản ngay tại màn hình đăng nhập (có thể ẩn liên kết `lnkRegister` trên `LoginForm` nếu chỉ muốn admin tạo tài khoản).
- **Quản lý đầy đủ Sách, Thể loại & Độc giả**:
  - Tìm kiếm, lọc, sắp xếp, thêm/sửa/xóa sách và xuất/nhập dữ liệu JSON (`MainForm`).
  - Quản lý danh mục thể loại (`CategoriesForm`) và hồ sơ độc giả (`ReadersForm`).
- **Mượn / Trả sách & Thống kê**:
  - Lập phiếu mượn, xử lý trả sách (`BorrowForm`) và xem số liệu thống kê (`StatsForm`).
  - Các thao tác lập phiếu và trả sách thực thi trong một **transaction** để đảm bảo tính toàn vẹn dữ liệu.
- **Quy tắc nghiệp vụ rõ ràng**:
  - Không cho phép mượn vượt quá số lượng khả dụng hiện có.
  - Giới hạn mỗi độc giả tối đa **3 cuốn sách** chưa trả.
  - Khi trả sách sẽ cộng lại số lượng khả dụng và ngăn chặn thao tác trả trùng lặp hai lần.

## 2. Cấu Trúc Mã Nguồn

```text
LibraryApp/
├── Database.sql                  # Script tạo CSDL LibraryDB (6 bảng) và dữ liệu mẫu
├── appsettings.json              # Cấu hình chuỗi kết nối SQL Server
├── LibraryApp.sln                # Solution của dự án
├── Program.cs                    # Điểm khởi chạy ứng dụng Windows Forms
├── UiHelper.cs                   # Hỗ trợ tiện ích giao diện dùng chung
├── LoginForm.cs (.Designer.cs)   # Màn hình đăng nhập
├── RegisterForm.cs (.Designer.cs)# Màn hình đăng ký tài khoản
├── MainForm.cs (.Designer.cs)    # Màn hình chính quản lý sách & xuất/nhập JSON
├── CategoriesForm.cs (.Designer.cs)# Màn hình quản lý thể loại
├── ReadersForm.cs (.Designer.cs) # Màn hình quản lý độc giả
├── BorrowForm.cs (.Designer.cs)  # Màn hình lập phiếu mượn & trả sách
├── StatsForm.cs (.Designer.cs)   # Màn hình thống kê
├── Services/                     # Tầng nghiệp vụ (Business Logic)
│   ├── AuthService.cs            # Xác thực, băm mật khẩu PBKDF2-SHA256 & đăng ký
│   ├── Session.cs                # Quản lý phiên đăng nhập hiện tại
│   ├── BookService.cs            # Nghiệp vụ quản lý sách
│   ├── CategoryService.cs        # Nghiệp vụ quản lý thể loại
│   ├── ReaderService.cs          # Nghiệp vụ quản lý độc giả
│   ├── BorrowService.cs          # Nghiệp vụ mượn/trả sách & transaction
│   ├── StatsService.cs           # Nghiệp vụ tổng hợp thống kê
│   └── DataExchangeService.cs    # Xuất / nhập dữ liệu JSON
├── Repositories/                 # Truy vấn dữ liệu qua EF Core
├── Data/                         # DbContext & cấu hình dữ liệu
├── Models/                       # Các thực thể / model dữ liệu
├── docs/
│   ├── Design.md                 # Use Case, Class Diagram, ERD (Mermaid)
│   └── TestCases.md              # Danh sách test case kiểm thử
└── Tests/
    └── LibraryApp.Tests.csproj   # Dự án kiểm thử (dùng CSDL InMemory)
3. Hướng Dẫn Cài Đặt & Sử Dụng
- Hệ điều hành: Windows
- SDK & Công cụ: .NET 10 SDK và Visual Studio (cài đặt workload .NET desktop development)
- Cơ sở dữ liệu: SQL Server (Bản đầy đủ, SQL Server Express hoặc LocalDB) và SSMS
Bước 1: Khởi tạo cơ sở dữ liệu
- Mở SQL Server Management Studio (SSMS) và chạy tệp Database.sql để tạo CSDL LibraryDB, 6 bảng và dữ liệu mẫu.
Bước 2: Cấu hình kết nối
- Mở tệp appsettings.json và cập nhật giá trị Server= phù hợp với môi trường SQL Server trên máy:
Loại SQL Server:	Giá trị Server=
Bản đầy đủ:	localhost
SQL Server Express:	.\SQLEXPRESS
LocalDB:	(localdb)\MSSQLLocalDB
Bước 3: Chạy ứng dụng
- Bằng Visual Studio: Mở LibraryApp.sln → nhấn F5 để biên dịch và chạy.
Bước 4: Đăng nhập & Thao tác cơ bản
- Đăng nhập bằng tài khoản mặc định do Database.sql khởi tạo: admin / admin123.

- Hoặc bấm Đăng ký ngay trên LoginForm để tạo tài khoản mới:

+ Họ tên: bắt buộc nhập.

+ Tên đăng nhập: từ 3–50 ký tự, chỉ gồm chữ không dấu, số, _ hoặc ., không trùng lặp.

+ Mật khẩu: tối thiểu 6 ký tự và khớp với ô nhập lại mật khẩu.

- Sau khi vào hệ thống, sử dụng các chức năng chính:

+ Quản lý sách (MainForm): tìm kiếm, lọc, sắp xếp, thêm/sửa/xóa sách, xuất/nhập JSON.

+ Quản lý thể loại (CategoriesForm) & Độc giả (ReadersForm): thêm/cập nhật thông tin danh mục và người mượn.

+ Mượn / Trả sách (BorrowForm): lập phiếu mượn (tuân thủ giới hạn tồn kho và tối đa 3 cuốn chưa trả/độc giả) và ghi nhận trả sách.

+ Thống kê (StatsForm): theo dõi số liệu thống kê của thư viện.

Bấm Đăng xuất ở màn hình chính khi cần kết thúc phiên và quay lại LoginForm.
