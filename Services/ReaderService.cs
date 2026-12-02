using System.Text.RegularExpressions;
using LibraryApp.Models;
using LibraryApp.Repositories;

namespace LibraryApp.Services;

public class ReaderService
{
    private static readonly Regex EmailRx = new(@"^[^@\s]+@[^@\s]+\.[^@\s]+$");
    private static readonly Regex PhoneRx = new(@"^\d{9,11}$");

    private readonly ReaderRepository _repo = new();

    public Task<List<Reader>> SearchAsync(string? keyword) => _repo.SearchAsync(keyword);

    public async Task AddAsync(Reader reader)
    {
        Validate(reader);
        if (await _repo.CardExistsAsync(reader.CardNumber))
            throw new BusinessException("Mã thẻ độc giả đã tồn tại.");
        await _repo.AddAsync(reader);
    }

    public async Task UpdateAsync(Reader reader)
    {
        Validate(reader);
        _ = await _repo.GetByIdAsync(reader.Id)
            ?? throw new BusinessException("Độc giả không tồn tại (có thể đã bị xóa).");
        if (await _repo.CardExistsAsync(reader.CardNumber, reader.Id))
            throw new BusinessException("Mã thẻ trùng với độc giả khác.");
        await _repo.UpdateAsync(reader);
    }

    public async Task DeleteAsync(int id)
    {
        _ = await _repo.GetByIdAsync(id)
            ?? throw new BusinessException("Độc giả không tồn tại (có thể đã bị xóa).");
        if (await _repo.HasTicketsAsync(id))
            throw new BusinessException("Độc giả đã có phiếu mượn nên không thể xóa.");
        await _repo.DeleteAsync(id);
    }

    private static void Validate(Reader r)
    {
        r.CardNumber = (r.CardNumber ?? "").Trim();
        r.FullName = (r.FullName ?? "").Trim();
        r.Phone = string.IsNullOrWhiteSpace(r.Phone) ? null : r.Phone.Trim();
        r.Email = string.IsNullOrWhiteSpace(r.Email) ? null : r.Email.Trim();

        if (r.CardNumber.Length == 0) throw new BusinessException("Mã thẻ không được để trống.");
        if (r.CardNumber.Length > 20) throw new BusinessException("Mã thẻ tối đa 20 ký tự.");
        if (r.FullName.Length == 0) throw new BusinessException("Họ tên không được để trống.");
        if (r.FullName.Length > 100) throw new BusinessException("Họ tên tối đa 100 ký tự.");
        if (r.Phone != null && !PhoneRx.IsMatch(r.Phone))
            throw new BusinessException("Số điện thoại phải gồm 9–11 chữ số.");
        if (r.Email != null && !EmailRx.IsMatch(r.Email))
            throw new BusinessException("Email không đúng định dạng.");
    }
}
