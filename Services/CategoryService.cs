using LibraryApp.Models;
using LibraryApp.Repositories;

namespace LibraryApp.Services;

public class CategoryService
{
    private readonly CategoryRepository _repo = new();

    public Task<List<Category>> GetAllAsync() => _repo.GetAllAsync();

    public async Task AddAsync(string? name)
    {
        name = Validate(name);
        if (await _repo.NameExistsAsync(name))
            throw new BusinessException("Thể loại này đã tồn tại.");
        await _repo.AddAsync(new Category { Name = name });
    }

    public async Task UpdateAsync(int id, string? name)
    {
        name = Validate(name);
        var old = await _repo.GetByIdAsync(id)
                  ?? throw new BusinessException("Thể loại không tồn tại (có thể đã bị xóa).");
        if (await _repo.NameExistsAsync(name, id))
            throw new BusinessException("Đã có thể loại khác trùng tên.");
        old.Name = name;
        await _repo.UpdateAsync(old);
    }

    public async Task DeleteAsync(int id)
    {
        _ = await _repo.GetByIdAsync(id)
            ?? throw new BusinessException("Thể loại không tồn tại (có thể đã bị xóa).");
        int count = await _repo.CountBooksAsync(id);
        if (count > 0)
            throw new BusinessException($"Thể loại đang có {count} cuốn sách, không thể xóa.");
        await _repo.DeleteAsync(id);
    }

    private static string Validate(string? name)
    {
        if (string.IsNullOrWhiteSpace(name)) throw new BusinessException("Tên thể loại không được để trống.");
        name = name.Trim();
        if (name.Length > 100) throw new BusinessException("Tên thể loại tối đa 100 ký tự.");
        return name;
    }
}
