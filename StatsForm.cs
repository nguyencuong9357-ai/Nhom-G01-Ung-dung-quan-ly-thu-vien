using LibraryApp.Services;

namespace LibraryApp;

public partial class StatsForm : Form
{
    private readonly StatsService _service = new();

    public StatsForm() => InitializeComponent();

    private void SetBusy(bool busy)
    {
        tblMain.Enabled = !busy;
        UseWaitCursor = busy;
    }

    private Task RunAsync(Func<Task> action) => UiHelper.RunAsync(action, SetBusy);

    private async void StatsForm_Load(object? sender, EventArgs e) => await RunAsync(LoadAsync);

    private async void btnRefresh_Click(object? sender, EventArgs e) => await RunAsync(LoadAsync);

    private async Task LoadAsync()
    {
        var s = await _service.GetStatsAsync();
        lblOnLoan.Text = s.BooksOnLoan.ToString();
        lblOverdue.Text = s.OverdueTickets.ToString();
        lblTotal.Text = s.TotalTickets.ToString();
        gridOverdue.DataSource = s.Overdue;
        gridMonth.DataSource = s.ByMonth;
        UiHelper.Deselect(gridOverdue);
        UiHelper.Deselect(gridMonth);
    }
}
