using LibraryApp.Models;
using LibraryApp.Repositories;

namespace LibraryApp.Services;

public record MonthStat(string Month, int Tickets, int Books);
public record OverdueRow(int TicketId, string Reader, DateTime DueDate, int DaysLate, string Books);
public record LibraryStats(int BooksOnLoan, int OverdueTickets, int TotalTickets,
                           List<MonthStat> ByMonth, List<OverdueRow> Overdue);

// Thống kê bằng LINQ.
public class StatsService
{
    public async Task<LibraryStats> GetStatsAsync(DateTime? today = null)
    {
        using var repo = new BorrowRepository();
        var tickets = await repo.SearchTicketsAsync(null, false);
        return Compute(tickets, (today ?? DateTime.Today).Date);
    }

    public static LibraryStats Compute(List<BorrowTicket> tickets, DateTime today)
    {
        int onLoan = tickets.Sum(t => t.UnreturnedCount);

        var overdue = tickets
            .Where(t => t.UnreturnedCount > 0 && t.DueDate.Date < today)
            .OrderBy(t => t.DueDate)
            .Select(t => new OverdueRow(
                t.Id,
                t.Reader?.FullName ?? "",
                t.DueDate,
                (today - t.DueDate.Date).Days,
                string.Join(", ", t.Details.Where(d => d.ReturnDate == null).Select(d => d.Book?.Title ?? ""))))
            .ToList();

        var byMonth = tickets
            .GroupBy(t => new { t.BorrowDate.Year, t.BorrowDate.Month })
            .OrderBy(g => g.Key.Year).ThenBy(g => g.Key.Month)
            .Select(g => new MonthStat($"{g.Key.Month:00}/{g.Key.Year}", g.Count(), g.Sum(t => t.Details.Count)))
            .ToList();

        return new LibraryStats(onLoan, overdue.Count, tickets.Count, byMonth, overdue);
    }
}
