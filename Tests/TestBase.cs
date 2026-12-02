using LibraryApp.Data;
using LibraryApp.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;

[assembly: CollectionBehavior(DisableTestParallelization = true)]

namespace LibraryApp.Tests;

// Mỗi test chạy trên một CSDL InMemory mới, đã có dữ liệu mẫu:
//   Category 1; Book 1..4 (mỗi cuốn SL 3, còn 3), Book 5 "Book Out" (SL 1, còn 0); Reader 1, 2.
public abstract class TestBase
{
    protected TestBase()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .ConfigureWarnings(w => w.Ignore(InMemoryEventId.TransactionIgnoredWarning))
            .Options;
        Db.Create = () => new AppDbContext(options);
        Seed();
    }

    private static void Seed()
    {
        using var db = Db.Create();
        db.Categories.Add(new Category { Name = "IT" });
        db.SaveChanges();
        db.Books.AddRange(
            new Book { Title = "Book A", Author = "Au1", CategoryId = 1, Quantity = 3, Available = 3 },
            new Book { Title = "Book B", Author = "Au2", CategoryId = 1, Quantity = 3, Available = 3 },
            new Book { Title = "Book C", Author = "Au3", CategoryId = 1, Quantity = 3, Available = 3 },
            new Book { Title = "Book D", Author = "Au4", CategoryId = 1, Quantity = 3, Available = 3 },
            new Book { Title = "Book Out", Author = "Au5", CategoryId = 1, Quantity = 1, Available = 0 });
        db.Readers.AddRange(
            new Reader { CardNumber = "DG1", FullName = "Reader One" },
            new Reader { CardNumber = "DG2", FullName = "Reader Two" });
        db.SaveChanges();
    }

    protected static int AvailableOf(int bookId)
    {
        using var db = Db.Create();
        return db.Books.Find(bookId)!.Available;
    }
}
