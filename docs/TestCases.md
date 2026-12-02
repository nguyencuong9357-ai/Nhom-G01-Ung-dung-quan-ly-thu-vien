# Test case – G01 Quản lý thư viện

Chạy: **Test → Run All Tests** trong Visual Studio (hoặc `dotnet test Tests/LibraryApp.Tests.csproj`).
Cột **Kết quả thực tế**: điền sau khi chạy (Đạt / Không đạt + ghi chú) và chụp ảnh Test Explorer đưa vào báo cáo.

| Mã | Loại | Tình huống | Kết quả kỳ vọng | Kết quả thực tế |
|---|---|---|---|---|
| TC01 | Bình thường | Lập phiếu mượn 2 cuốn còn hàng | Tạo phiếu, mỗi cuốn khả dụng giảm 1 | |
| TC02 | Quy tắc 1 | Mượn sách đã hết (khả dụng = 0) | Báo lỗi "đã hết", không trừ kho | |
| TC03 | Quy tắc 2 | Đang giữ 2 cuốn, mượn thêm 2 (tổng 4) | Báo lỗi "tối đa 3", không trừ kho | |
| TC04 | Quy tắc 2 (biên) | Mượn đúng 3 cuốn, rồi mượn thêm 1 | Lần 1 thành công, lần 2 báo lỗi | |
| TC05 | Dữ liệu rỗng | Lập phiếu không chọn sách | Báo lỗi | |
| TC06 | Dữ liệu sai | Hạn trả trước ngày mượn | Báo lỗi "Hạn trả..." | |
| TC07 | Không tìm thấy | Độc giả không tồn tại | Báo lỗi "không tồn tại" | |
| TC08 | Quy tắc 3 | Trả sách | Khả dụng +1, ghi ngày trả | |
| TC09 | Quy tắc 3 | Trả cùng một cuốn hai lần | Lần 2 báo lỗi, khả dụng không tăng thêm | |
| TC10 | Không tìm thấy | Trả dòng mượn không tồn tại | Báo lỗi | |
| TC11 | Event | Lập phiếu | Event TicketCreated được kích hoạt với đúng mã phiếu | |
| TC12 | Tìm kiếm | Tìm phiếu theo tên độc giả "Two" | Chỉ trả phiếu của Reader Two | |
| TC13 | Bình thường | Thêm sách hợp lệ SL 4 | Lưu thành công, khả dụng = 4 | |
| TC14 | Trùng | Thêm sách trùng tên + tác giả | Báo lỗi "đã tồn tại" | |
| TC15 | Dữ liệu rỗng | Thêm sách tên toàn khoảng trắng | Báo lỗi | |
| TC16 | Không tìm thấy | Xóa sách mã 999 | Báo lỗi | |
| TC17 | Nghiệp vụ / khóa ngoại | Xóa sách đang có người mượn | Báo lỗi "đang có người mượn" | |
| TC18 | Nghiệp vụ | Sửa tổng số lượng nhỏ hơn số đang mượn | Báo lỗi | |
| TC19 | Tìm kiếm | Tìm sách theo tác giả "Au3" | Chỉ trả "Book C" | |
| TC20 | Trùng | Thêm thể loại trùng tên | Báo lỗi | |
| TC21 | Khóa ngoại | Xóa thể loại còn sách | Báo lỗi "không thể xóa" | |
| TC22 | Trùng | Thêm độc giả trùng mã thẻ | Báo lỗi | |
| TC23 | Dữ liệu sai | Độc giả có email sai định dạng | Báo lỗi | |
| TC24 | Khóa ngoại | Xóa độc giả đã có phiếu mượn | Báo lỗi | |
| TC25 | Thống kê LINQ | 2 phiếu (1 quá hạn 2 sách, 1 đã trả) tháng 10/2026, ngày 24/11/2026 | Đang mượn 2; quá hạn 1 (trễ 40 ngày); tháng 10/2026 có 2 phiếu 3 cuốn | |
| TC26 | Đăng nhập | Đúng tên đăng nhập và mật khẩu | Trả về tài khoản | |
| TC27 | Đăng nhập | Đúng tên, sai mật khẩu | Báo lỗi "không đúng" | |
| TC28 | Bảo mật | Sai tên đăng nhập so với sai mật khẩu | Cùng một thông báo (không lộ tài khoản nào tồn tại) | |
| TC29 | Dữ liệu rỗng | Bỏ trống tên đăng nhập hoặc mật khẩu | Báo lỗi tương ứng | |
| TC30 | Dữ liệu | Tên đăng nhập có khoảng trắng thừa | Vẫn đăng nhập được | |
| TC31 | Băm mật khẩu | Băm cùng mật khẩu hai lần | Hai chuỗi khác nhau (muối ngẫu nhiên) nhưng đều xác thực đúng | |
| TC32 | Dữ liệu hỏng | Chuỗi băm trong DB sai định dạng | Trả về "không khớp", không văng lỗi | |
| TC33 | Đăng ký | Dữ liệu hợp lệ (tên có khoảng trắng thừa) | Tạo tài khoản, đăng nhập được, mật khẩu không lưu dạng thô | |
| TC34 | Đăng ký | Tên đăng nhập đã tồn tại | Báo "đã tồn tại" | |
| TC35 | Đăng ký | Mật khẩu ngắn hơn 6 ký tự | Báo lỗi | |
| TC36 | Đăng ký | Nhập lại mật khẩu không khớp | Báo "không khớp" | |
| TC37 | Đăng ký | Tên đăng nhập quá ngắn / có dấu / có khoảng trắng / có @ | Báo lỗi | |
| TC38 | Đăng ký | Bỏ trống họ tên | Báo lỗi | |

## Kiểm thử thủ công thêm (nên chạy trước khi demo)
| Mã | Tình huống | Kỳ vọng | Thực tế |
|---|---|---|---|
| M01 | Tắt dịch vụ SQL Server rồi mở app | Hiện thông báo lỗi kết nối, app không văng | |
| M02 | Mở app, nhập sai mật khẩu | Hiện thông báo đỏ ngay trên form đăng nhập, ô mật khẩu được xóa | |
| M03 | Đăng nhập admin / admin123 | Vào màn hình chính, thanh trạng thái hiện tên người dùng | |
| M04 | Xuất JSON rồi nhập lại | Báo bỏ qua toàn bộ vì đã trùng | |
| M05 | Lập phiếu, đóng và mở lại app | Phiếu vẫn còn (dữ liệu bền vững) | |
| M08 | Ở form đăng nhập bấm "Đăng ký", tạo tài khoản hợp lệ | Quay lại form đăng nhập, tên đăng nhập đã điền sẵn, đăng nhập được | |
| M06 | Bấm Đăng xuất | Quay lại form đăng nhập; không đăng nhập thì không vào được màn hình chính | |
| M07 | Ở form đăng nhập bấm Enter / Esc | Enter = Đăng nhập, Esc = Thoát | |
