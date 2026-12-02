# Phân tích – thiết kế G01: Quản lý thư viện

## 1. Use Case
Tác nhân: **Thủ thư**.

| Mã | Use case | Mô tả ngắn |
|---|---|---|
| UC01 | Quản lý sách | Thêm, sửa, xóa; tìm theo tên/tác giả/thể loại; lọc; sắp xếp |
| UC02 | Quản lý thể loại | Thêm, sửa, xóa (không xóa khi còn sách) |
| UC03 | Quản lý độc giả | Thêm, sửa, xóa, tìm kiếm (không xóa khi đã có phiếu) |
| UC04 | Lập phiếu mượn | Chọn độc giả, nhiều sách, ngày mượn, hạn trả |
| UC05 | Trả sách | Ghi ngày trả và tình trạng; cộng lại số lượng khả dụng |
| UC06 | Tìm phiếu mượn | Theo độc giả; lọc phiếu chưa trả hết |
| UC07 | Xem thống kê | Sách đang mượn, phiếu quá hạn, lượt mượn theo tháng |
| UC08 | Xuất/nhập JSON | Sao lưu/nạp danh sách sách |
| UC09 | Đăng nhập / Đăng xuất | Thủ thư phải đăng nhập mới dùng được các chức năng khác |
| UC10 | Đăng ký tài khoản | Người dùng mới tự tạo tài khoản từ màn hình đăng nhập |

```mermaid
flowchart LR
    TT([Thủ thư]) --> UC01[Quản lý sách]
    TT --> UC02[Quản lý thể loại]
    TT --> UC03[Quản lý độc giả]
    TT --> UC04[Lập phiếu mượn]
    TT --> UC05[Trả sách]
    TT --> UC06[Tìm phiếu mượn]
    TT --> UC07[Xem thống kê]
    TT --> UC08[Xuất/nhập JSON]
    TT --> UC09[Đăng nhập / Đăng xuất]
    TT --> UC10[Đăng ký tài khoản]
    UC01 -. include .-> UC09
    UC02 -. include .-> UC09
    UC03 -. include .-> UC09
    UC04 -. include .-> UC09
    UC05 -. include .-> UC09
    UC06 -. include .-> UC09
    UC07 -. include .-> UC09
    UC08 -. include .-> UC09
```

## 2. ERD
```mermaid
erDiagram
    Categories ||--o{ Books : "có"
    Readers ||--o{ BorrowTickets : "mượn"
    BorrowTickets ||--|{ BorrowDetails : "gồm"
    Books ||--o{ BorrowDetails : "được mượn"

    Categories { int Id PK
                 nvarchar Name UK }
    Books { int Id PK
            nvarchar Title
            nvarchar Author
            nvarchar Description
            int CategoryId FK
            int Quantity
            int Available }
    Readers { int Id PK
              nvarchar CardNumber UK
              nvarchar FullName
              nvarchar Phone
              nvarchar Email }
    BorrowTickets { int Id PK
                    int ReaderId FK
                    date BorrowDate
                    date DueDate }
    BorrowDetails { int Id PK
                    int TicketId FK
                    int BookId FK
                    date ReturnDate
                    nvarchar ReturnCondition }
    Users { int Id PK
            nvarchar Username UK
            nvarchar PasswordHash
            nvarchar FullName }
```
Bảng `Users` độc lập, không có khóa ngoại. Mật khẩu lưu dạng băm PBKDF2-SHA256 kèm muối ngẫu nhiên.

## 3. Class Diagram (tầng Model và Service chính)
```mermaid
classDiagram
    class Category { +int Id +string Name }
    class Book { +int Id +string Title +string Author +string Description +int Quantity +int Available }
    class Reader { +int Id +string CardNumber +string FullName +string Phone +string Email }
    class BorrowTicket { +int Id +DateTime BorrowDate +DateTime DueDate +StatusAt(today) }
    class BorrowDetail { +int Id +DateTime ReturnDate +string ReturnCondition }
    class BorrowService { +CreateTicketAsync() +ReturnBookAsync() +event TicketCreated +event BookReturned }
    class StatsService { +GetStatsAsync() +Compute() }
    class User { +int Id +string Username +string PasswordHash +string FullName }
    class AuthService { +LoginAsync() +RegisterAsync() +HashPassword() +Verify() }
    class Session { +User CurrentUser }
    class BorrowRepository { +BeginTransactionAsync() +SaveAsync() }

    Category "1" --> "*" Book
    Reader "1" --> "*" BorrowTicket
    BorrowTicket "1" *-- "1..*" BorrowDetail
    Book "1" <-- "*" BorrowDetail
    BorrowService ..> BorrowRepository
    StatsService ..> BorrowRepository
    AuthService ..> User
    Session --> User
```

## 4. Kiến trúc
Presentation (WinForms Form) → Business Logic (Services, ném `BusinessException`) → Data Access (Repositories + EF Core) → SQL Server.
Giao diện không chứa truy vấn; `Db.Create` là điểm duy nhất tạo `DbContext` nên test thay được bằng InMemory.

## 5. Luồng đăng nhập
`Program.Main` → `LoginForm` (gọi `AuthService.LoginAsync`) → thành công thì lưu `Session.CurrentUser` và mở `MainForm`.
Bấm **Đăng xuất** trên `MainForm` thì xóa `Session.CurrentUser` và quay lại `LoginForm`. Đóng form đăng nhập thì thoát ứng dụng.
Từ `LoginForm`, liên kết **Đăng ký** mở `RegisterForm` (gọi `AuthService.RegisterAsync`); tạo xong thì quay lại form đăng nhập với tên đăng nhập điền sẵn.
