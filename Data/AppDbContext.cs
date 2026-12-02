using LibraryApp.Models;
using Microsoft.EntityFrameworkCore;

namespace LibraryApp.Data;

public class AppDbContext : DbContext
{
    public AppDbContext() { }
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Book> Books => Set<Book>();
    public DbSet<Category> Categories => Set<Category>();
    public DbSet<Reader> Readers => Set<Reader>();
    public DbSet<BorrowTicket> BorrowTickets => Set<BorrowTicket>();
    public DbSet<BorrowDetail> BorrowDetails => Set<BorrowDetail>();
    public DbSet<User> Users => Set<User>();

    // Chuỗi kết nối lấy từ appsettings.json (xem AppConfig).
    protected override void OnConfiguring(DbContextOptionsBuilder options)
    {
        if (!options.IsConfigured)
            options.UseSqlServer(AppConfig.ConnectionString);
    }

    protected override void OnModelCreating(ModelBuilder mb)
    {
        mb.Entity<Book>(e =>
        {
            e.Property(b => b.Title).HasMaxLength(200);
            e.Property(b => b.Author).HasMaxLength(100);
            e.Property(b => b.Description).HasMaxLength(500);
            e.Property(b => b.CoverImage).HasColumnType("varbinary(max)");
            e.HasIndex(b => new { b.Title, b.Author }).IsUnique();
            e.HasOne(b => b.Category).WithMany(c => c.Books)
             .HasForeignKey(b => b.CategoryId).OnDelete(DeleteBehavior.Restrict);
        });

        mb.Entity<Reader>(e =>
        {
            e.Property(r => r.CardNumber).HasMaxLength(20);
            e.Property(r => r.FullName).HasMaxLength(100);
            e.Property(r => r.Phone).HasMaxLength(15);
            e.Property(r => r.Email).HasMaxLength(100);
            e.HasIndex(r => r.CardNumber).IsUnique();
        });

        mb.Entity<User>(e =>
        {
            e.Property(u => u.Username).HasMaxLength(50);
            e.Property(u => u.PasswordHash).HasMaxLength(200);
            e.Property(u => u.FullName).HasMaxLength(100);
            e.HasIndex(u => u.Username).IsUnique();
        });

        mb.Entity<BorrowTicket>(e =>
        {
            e.Property(t => t.BorrowDate).HasColumnType("date");
            e.Property(t => t.DueDate).HasColumnType("date");
            e.HasOne(t => t.Reader).WithMany(r => r.Tickets)
             .HasForeignKey(t => t.ReaderId).OnDelete(DeleteBehavior.Restrict);
        });

        mb.Entity<BorrowDetail>(e =>
        {
            e.Property(d => d.ReturnDate).HasColumnType("date");
            e.Property(d => d.ReturnCondition).HasMaxLength(100);
            e.HasIndex(d => new { d.TicketId, d.BookId }).IsUnique();
            e.HasOne(d => d.Ticket).WithMany(t => t.Details)
             .HasForeignKey(d => d.TicketId).OnDelete(DeleteBehavior.Cascade);
            e.HasOne(d => d.Book).WithMany()
             .HasForeignKey(d => d.BookId).OnDelete(DeleteBehavior.Restrict);
        });
    }
}
