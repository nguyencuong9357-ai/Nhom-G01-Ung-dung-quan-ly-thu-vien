namespace LibraryApp.Services;

// Lỗi vi phạm quy tắc nghiệp vụ -> hiển thị cho người dùng bằng cảnh báo.
public class BusinessException : Exception
{
    public BusinessException(string message) : base(message) { }
}
