using System.Text.Encodings.Web;
using System.IO;
using System.Text.Json;
using LibraryApp.Models;
using LibraryApp.Repositories;

namespace LibraryApp.Services;

public record BookDto(string Title, string Author, string Category, int Quantity, string? Description, string? CoverBase64 = null);

// Xuất/nhập danh sách sách dạng JSON (đọc/ghi file bất đồng bộ).
public class DataExchangeService
{
    private static readonly JsonSerializerOptions Opt = new()
    {
        WriteIndented = true,
        PropertyNameCaseInsensitive = true,
        Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping   // giữ nguyên chữ tiếng Việt
    };

    public async Task<int> ExportBooksAsync(string path)
    {
        var books = await new BookRepository().SearchAsync(null, null);
        var dtos = books.Select(b => new BookDto(b.Title, b.Author, b.Category?.Name ?? "", b.Quantity, b.Description,
            b.CoverImage == null ? null : Convert.ToBase64String(b.CoverImage))).ToList();
        await using var fs = File.Create(path);
        await JsonSerializer.SerializeAsync(fs, dtos, Opt);
        return dtos.Count;
    }

    public async Task<(int Added, int Skipped)> ImportBooksAsync(string path)
    {
        if (!File.Exists(path)) throw new BusinessException("Không tìm thấy file đã chọn.");

        List<BookDto>? dtos;
        try
        {
            await using var fs = File.OpenRead(path);
            dtos = await JsonSerializer.DeserializeAsync<List<BookDto>>(fs, Opt);
        }
        catch (JsonException)
        {
            throw new BusinessException("File JSON không đúng định dạng.");
        }
        if (dtos == null || dtos.Count == 0) throw new BusinessException("File không có dữ liệu sách.");

        var bookRepo = new BookRepository();
        var catRepo = new CategoryRepository();
        int added = 0, skipped = 0;

        foreach (var dto in dtos)
        {
            if (string.IsNullOrWhiteSpace(dto.Title) || string.IsNullOrWhiteSpace(dto.Author)
                || string.IsNullOrWhiteSpace(dto.Category) || dto.Quantity < 0)
            {
                skipped++; continue;
            }
            var title = dto.Title.Trim();
            var author = dto.Author.Trim();
            if (await bookRepo.ExistsAsync(title, author)) { skipped++; continue; }

            var catName = dto.Category.Trim();
            var cat = await catRepo.GetByNameAsync(catName)
                      ?? await catRepo.AddAsync(new Category { Name = catName });

            await bookRepo.AddAsync(new Book
            {
                Title = title, Author = author, CategoryId = cat.Id,
                Quantity = dto.Quantity, Available = dto.Quantity,
                Description = string.IsNullOrWhiteSpace(dto.Description) ? null : dto.Description.Trim(),
                CoverImage = DecodeCover(dto.CoverBase64)
            });
            added++;
        }
        return (added, skipped);
    }

    private static byte[]? DecodeCover(string? base64)
    {
        if (string.IsNullOrWhiteSpace(base64)) return null;
        try { return Convert.FromBase64String(base64); }
        catch (FormatException) { return null; }   // ảnh hỏng thì bỏ qua, vẫn nhập sách
    }
}
