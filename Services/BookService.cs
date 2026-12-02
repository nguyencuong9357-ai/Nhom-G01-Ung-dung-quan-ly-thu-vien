using LibraryApp.Models;
using LibraryApp.Repositories;

namespace LibraryApp.Services;

// Tầng Business Logic: kiểm tra dữ liệu và quy tắc nghiệp vụ.
public class BookService
{
    private readonly BookRepository _repo = new();

    public Task<List<Book>> SearchAsync(string? keyword, int? categoryId)
        => _repo.SearchAsync(keyword, categoryId);

    public Task<List<Category>> GetCategoriesAsync() => _repo.GetCategoriesAsync();

    public async Task AddAsync(Book book)
    {
        Validate(book);
        if (await _repo.ExistsAsync(book.Title, book.Author))
            throw new BusinessException("Sách này (cùng tên và tác giả) đã tồn tại.");

        book.Available = book.Quantity; // sách mới: tất cả đều khả dụng
        await _repo.AddAsync(book);
    }

    public async Task UpdateAsync(Book book)
    {
        Validate(book);
        var old = await _repo.GetByIdAsync(book.Id)
                  ?? throw new BusinessException("Sách không tồn tại (có thể đã bị xóa).");
        if (await _repo.ExistsAsync(book.Title, book.Author, book.Id))
            throw new BusinessException("Đã có sách khác trùng tên và tác giả.");

        int borrowed = old.Quantity - old.Available;
        if (book.Quantity < borrowed)
            throw new BusinessException($"Đang có {borrowed} cuốn được mượn, tổng số lượng không thể nhỏ hơn con số này.");

        book.Available = book.Quantity - borrowed;
        await _repo.UpdateAsync(book);
    }

    public async Task DeleteAsync(int id)
    {
        var book = await _repo.GetByIdAsync(id)
                   ?? throw new BusinessException("Sách không tồn tại (có thể đã bị xóa).");
        if (book.Quantity != book.Available)
            throw new BusinessException("Không thể xóa sách đang có người mượn.");
        if (await _repo.HasBorrowHistoryAsync(id))
            throw new BusinessException("Sách đã có lịch sử mượn trả nên không thể xóa (để giữ dữ liệu phiếu mượn).");
        await _repo.DeleteAsync(id);
    }

    private static void Validate(Book b)
    {
        if (string.IsNullOrWhiteSpace(b.Title)) throw new BusinessException("Tên sách không được để trống.");
        if (string.IsNullOrWhiteSpace(b.Author)) throw new BusinessException("Tác giả không được để trống.");
        if (b.CategoryId <= 0) throw new BusinessException("Vui lòng chọn thể loại.");
        if (b.Quantity < 0) throw new BusinessException("Số lượng không được âm.");
        b.Title = b.Title.Trim();
        b.Author = b.Author.Trim();
        b.Description = string.IsNullOrWhiteSpace(b.Description) ? null : b.Description.Trim();
        if (b.Title.Length > 200) throw new BusinessException("Tên sách tối đa 200 ký tự.");
        if (b.Author.Length > 100) throw new BusinessException("Tên tác giả tối đa 100 ký tự.");
        if (b.Description is { Length: > 500 }) throw new BusinessException("Mô tả tối đa 500 ký tự.");
    }
}
