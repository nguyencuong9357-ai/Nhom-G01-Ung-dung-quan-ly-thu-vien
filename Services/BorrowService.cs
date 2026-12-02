using LibraryApp.Models;
using LibraryApp.Repositories;

namespace LibraryApp.Services;

// Nghiệp vụ mượn/trả. Mỗi thao tác chạy trong MỘT transaction: lỗi ở bước nào thì hoàn tác tất cả.
public class BorrowService
{
    public const int MaxUnreturnedPerReader = 3;

    // Event/Delegate: giao diện đăng ký để biết khi nào có phiếu mới / có sách được trả.
    public event Action<BorrowTicket>? TicketCreated;
    public event Action<BorrowDetail>? BookReturned;

    public async Task<BorrowTicket> CreateTicketAsync(int readerId, DateTime borrowDate, DateTime dueDate, IEnumerable<int> bookIds)
    {
        var ids = bookIds.Distinct().ToList();
        if (readerId <= 0) throw new BusinessException("Vui lòng chọn độc giả.");
        if (ids.Count == 0) throw new BusinessException("Phiếu mượn phải có ít nhất 1 cuốn sách.");
        if (dueDate.Date < borrowDate.Date) throw new BusinessException("Hạn trả không được trước ngày mượn.");

        using var repo = new BorrowRepository();
        await using var tx = await repo.BeginTransactionAsync();

        var reader = await repo.GetReaderAsync(readerId)
                     ?? throw new BusinessException("Độc giả không tồn tại (có thể đã bị xóa).");

        // Quy tắc 2: mỗi độc giả tối đa 3 cuốn chưa trả tại một thời điểm.
        int unreturned = await repo.CountUnreturnedAsync(readerId);
        if (unreturned + ids.Count > MaxUnreturnedPerReader)
            throw new BusinessException(
                $"Độc giả {reader.FullName} đang giữ {unreturned} cuốn chưa trả. " +
                $"Chỉ được mượn tối đa {MaxUnreturnedPerReader} cuốn cùng lúc (chọn thêm {ids.Count} cuốn sẽ vượt giới hạn).");

        var books = await repo.GetBooksByIdsAsync(ids);
        if (books.Count != ids.Count)
            throw new BusinessException("Có sách không tồn tại (có thể đã bị xóa).");

        // Quy tắc 1: không mượn quá số lượng khả dụng.
        var outOfStock = books.FirstOrDefault(b => b.Available <= 0);
        if (outOfStock != null)
            throw new BusinessException($"Sách \"{outOfStock.Title}\" đã hết, không thể mượn.");

        var ticket = new BorrowTicket { ReaderId = readerId, BorrowDate = borrowDate.Date, DueDate = dueDate.Date };
        foreach (var b in books)
        {
            b.Available--;
            ticket.Details.Add(new BorrowDetail { BookId = b.Id });
        }
        repo.AddTicket(ticket);
        await repo.SaveAsync();
        await tx.CommitAsync();

        TicketCreated?.Invoke(ticket);
        return ticket;
    }

    // Quy tắc 3: trả sách cộng lại số lượng khả dụng, không cho trả hai lần.
    public async Task ReturnBookAsync(int detailId, string? condition, DateTime? returnDate = null)
    {
        using var repo = new BorrowRepository();
        await using var tx = await repo.BeginTransactionAsync();

        var d = await repo.GetDetailAsync(detailId)
                ?? throw new BusinessException("Dòng mượn sách không tồn tại.");
        if (d.ReturnDate != null)
            throw new BusinessException("Sách này đã được trả, không thể trả hai lần.");

        var date = (returnDate ?? DateTime.Today).Date;
        if (date < d.Ticket!.BorrowDate.Date)
            throw new BusinessException("Ngày trả không được trước ngày mượn.");

        d.ReturnDate = date;
        d.ReturnCondition = string.IsNullOrWhiteSpace(condition) ? "Nguyên vẹn" : condition.Trim();
        if (d.Book!.Available < d.Book.Quantity) d.Book.Available++;

        await repo.SaveAsync();
        await tx.CommitAsync();

        BookReturned?.Invoke(d);
    }

    public async Task<List<BorrowTicket>> SearchTicketsAsync(string? readerKeyword, bool onlyOutstanding)
    {
        using var repo = new BorrowRepository();
        return await repo.SearchTicketsAsync(readerKeyword, onlyOutstanding);
    }

    public Task<List<Reader>> GetReadersAsync() => new ReaderRepository().SearchAsync(null);

    public async Task<List<Book>> GetBorrowableBooksAsync()
        => (await new BookRepository().SearchAsync(null, null)).Where(b => b.Available > 0).ToList();
}
