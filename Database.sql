-- =====================================================================
-- LibraryDB - G01 Quản lý thư viện (6 bảng)
-- CHÚ Ý: script này XÓA và TẠO LẠI toàn bộ bảng, dữ liệu cũ sẽ mất.
-- Có thể chạy lại nhiều lần.
-- =====================================================================
IF DB_ID('LibraryDB') IS NULL CREATE DATABASE LibraryDB;
GO
USE LibraryDB;
GO

-- Xóa bảng theo thứ tự con -> cha
IF OBJECT_ID('BorrowDetails', 'U') IS NOT NULL DROP TABLE BorrowDetails;
IF OBJECT_ID('BorrowTickets', 'U') IS NOT NULL DROP TABLE BorrowTickets;
IF OBJECT_ID('Readers',       'U') IS NOT NULL DROP TABLE Readers;
IF OBJECT_ID('Books',         'U') IS NOT NULL DROP TABLE Books;
IF OBJECT_ID('Categories',    'U') IS NOT NULL DROP TABLE Categories;
IF OBJECT_ID('Users',         'U') IS NOT NULL DROP TABLE Users;
GO

-- Tài khoản đăng nhập. Mật khẩu lưu dạng băm PBKDF2 (không lưu mật khẩu thô).
CREATE TABLE Users (
    Id           INT IDENTITY PRIMARY KEY,
    Username     NVARCHAR(50)  NOT NULL UNIQUE,
    PasswordHash NVARCHAR(200) NOT NULL,
    FullName     NVARCHAR(100) NOT NULL
);

CREATE TABLE Categories (
    Id   INT IDENTITY PRIMARY KEY,
    Name NVARCHAR(100) NOT NULL UNIQUE
);

CREATE TABLE Books (
    Id         INT IDENTITY PRIMARY KEY,
    Title      NVARCHAR(200) NOT NULL,
    Author     NVARCHAR(100) NOT NULL,
    Description NVARCHAR(500) NULL,             -- mô tả sách (tùy chọn)
    CoverImage VARBINARY(MAX) NULL,             -- ảnh bìa (tùy chọn)
    CategoryId INT NOT NULL REFERENCES Categories(Id),
    Quantity   INT NOT NULL CHECK (Quantity >= 0),
    Available  INT NOT NULL CHECK (Available >= 0),
    CONSTRAINT CK_Books_Available CHECK (Available <= Quantity),
    CONSTRAINT UQ_Books_TitleAuthor UNIQUE (Title, Author)
);

CREATE TABLE Readers (
    Id         INT IDENTITY PRIMARY KEY,
    CardNumber NVARCHAR(20)  NOT NULL UNIQUE,   -- mã thẻ độc giả
    FullName   NVARCHAR(100) NOT NULL,
    Phone      NVARCHAR(15)  NULL,
    Email      NVARCHAR(100) NULL
);

CREATE TABLE BorrowTickets (
    Id         INT IDENTITY PRIMARY KEY,
    ReaderId   INT  NOT NULL REFERENCES Readers(Id),
    BorrowDate DATE NOT NULL,
    DueDate    DATE NOT NULL,
    CONSTRAINT CK_Ticket_Due CHECK (DueDate >= BorrowDate)
);

-- Mỗi dòng = 1 cuốn sách trong phiếu (mỗi cuốn mượn 1 bản).
-- ReturnDate = NULL nghĩa là chưa trả. Chặn trả hai lần bằng cách kiểm tra NULL.
CREATE TABLE BorrowDetails (
    Id              INT IDENTITY PRIMARY KEY,
    TicketId        INT NOT NULL REFERENCES BorrowTickets(Id) ON DELETE CASCADE,
    BookId          INT NOT NULL REFERENCES Books(Id),
    ReturnDate      DATE NULL,
    ReturnCondition NVARCHAR(100) NULL,         -- tình trạng khi trả (nguyên vẹn, rách...)
    CONSTRAINT UQ_Detail_TicketBook UNIQUE (TicketId, BookId)
);
GO

-- ---------------------------- DỮ LIỆU MẪU ----------------------------
-- Tài khoản mặc định:  admin / admin123   (nên đổi sau khi cài đặt)
INSERT INTO Users(Username, PasswordHash, FullName) VALUES
 (N'admin', N'PBKDF2$100000$SHVfohgR9ce0RwAXu59WmQ==$nvT3+tQdD2+DrNojR43dOIXjVnwFJIQKdwHoLYP7wqs=', N'Quản trị viên');

INSERT INTO Categories(Name) VALUES
 (N'Công nghệ thông tin'), (N'Văn học'), (N'Kinh tế'), (N'Khoa học');

-- Available đã khớp với số cuốn chưa trả trong BorrowDetails bên dưới
INSERT INTO Books(Title, Author, CategoryId, Quantity, Available) VALUES
 (N'Lập trình C# cơ bản',    N'Nguyễn Văn A',    1, 5, 4),
 (N'Cấu trúc dữ liệu',       N'Trần Thị B',      1, 3, 2),
 (N'Dế Mèn phiêu lưu ký',    N'Tô Hoài',         2, 4, 3),
 (N'Kinh tế học vi mô',      N'Lê Văn C',        3, 2, 2),
 (N'Vũ trụ trong vỏ hạt dẻ', N'Stephen Hawking', 4, 3, 3);

INSERT INTO Readers(CardNumber, FullName, Phone, Email) VALUES
 (N'DG001', N'Phạm Minh Anh', N'0900000001', N'anh@example.com'),
 (N'DG002', N'Lê Quốc Bảo',   N'0900000002', N'bao@example.com'),
 (N'DG003', N'Nguyễn Thu Hà', N'0900000003', N'ha@example.com'),
 (N'DG004', N'Trần Đức Khoa', N'0900000004', N'khoa@example.com');

INSERT INTO BorrowTickets(ReaderId, BorrowDate, DueDate) VALUES
 (1, '2026-10-01', '2026-10-15'),   -- Id=1: QUÁ HẠN, còn 2 cuốn chưa trả
 (2, '2026-11-15', '2026-12-15'),   -- Id=2: đang mượn, chưa đến hạn
 (1, '2026-09-05', '2026-09-19'),   -- Id=3: đã trả hết
 (3, '2026-10-10', '2026-10-24');   -- Id=4: đã trả hết

INSERT INTO BorrowDetails(TicketId, BookId, ReturnDate, ReturnCondition) VALUES
 (1, 2, NULL, NULL),
 (1, 1, NULL, NULL),
 (2, 3, NULL, NULL),
 (3, 4, '2026-09-18', N'Nguyên vẹn'),
 (4, 1, '2026-10-20', N'Nguyên vẹn'),
 (4, 5, '2026-10-20', N'Rách bìa nhẹ');
GO
