using LibraryApp.Models;
using LibraryApp.Services;

namespace LibraryApp;

public partial class BorrowForm : Form
{
    private readonly BorrowService _service = new();
    private bool _binding;

    public BorrowForm()
    {
        InitializeComponent();
        // Đăng ký event của tầng nghiệp vụ để cập nhật thanh trạng thái
        _service.TicketCreated += t => lblStatus.Text = $"Đã lập phiếu #{t.Id} ({t.Details.Count} cuốn).";
        _service.BookReturned += d => lblStatus.Text = $"Đã nhận trả sách \"{d.Book?.Title}\" (phiếu #{d.TicketId}).";
    }

    private BorrowTicket? SelectedTicket => UiHelper.SelectedItem<BorrowTicket>(gridTickets);
    private BorrowDetail? SelectedDetail => UiHelper.SelectedItem<BorrowDetail>(gridDetails);

    private void SetBusy(bool busy)
    {
        tblMain.Enabled = !busy;
        UseWaitCursor = busy;
    }

    private Task RunAsync(Func<Task> action) => UiHelper.RunAsync(action, SetBusy);

    private async void BorrowForm_Load(object? sender, EventArgs e)
    {
        dpBorrow.Value = DateTime.Today;
        dpDue.Value = DateTime.Today.AddDays(14);
        await RunAsync(async () =>
        {
            cboReader.DataSource = await _service.GetReadersAsync();
            cboReader.SelectedIndex = -1;
            await LoadBooksAsync();
            await LoadTicketsAsync();
        });
    }

    private async Task LoadBooksAsync()
    {
        lstBooks.DataSource = await _service.GetBorrowableBooksAsync();
        lstBooks.ClearSelected();
    }

    private async Task LoadTicketsAsync(int? reselectId = null)
    {
        var tickets = await _service.SearchTicketsAsync(txtReader.Text, chkOutstanding.Checked);

        _binding = true;
        gridTickets.DataSource = tickets;
        UiHelper.Deselect(gridTickets);
        gridDetails.DataSource = null;
        _binding = false;

        // Chọn lại phiếu vừa thao tác để xem ngay chi tiết
        int idx = reselectId == null ? -1 : tickets.FindIndex(t => t.Id == reselectId);
        if (idx >= 0)
        {
            gridTickets.CurrentCell = gridTickets.Rows[idx].Cells[0];
            gridTickets.Rows[idx].Selected = true;
            ShowDetails();
        }
    }

    private void ShowDetails()
    {
        gridDetails.DataSource = SelectedTicket?.Details;
        UiHelper.Deselect(gridDetails);
    }

    private async void btnSearchTicket_Click(object? sender, EventArgs e) => await RunAsync(() => LoadTicketsAsync());

    private async void chkOutstanding_Click(object? sender, EventArgs e) => await RunAsync(() => LoadTicketsAsync());

    private async void txtReader_KeyDown(object? sender, KeyEventArgs e)
    {
        if (e.KeyCode != Keys.Enter) return;
        e.SuppressKeyPress = true;
        await RunAsync(() => LoadTicketsAsync());
    }

    private void gridTickets_SelectionChanged(object? sender, EventArgs e)
    {
        if (_binding) return;
        ShowDetails();
    }

    private async void btnCreate_Click(object? sender, EventArgs e) => await RunAsync(async () =>
    {
        var bookIds = lstBooks.SelectedItems.Cast<Book>().Select(b => b.Id).ToList();
        var ticket = await _service.CreateTicketAsync(
            cboReader.SelectedValue as int? ?? 0,
            dpBorrow.Value.Date,
            dpDue.Value.Date,
            bookIds);

        await LoadBooksAsync();
        await LoadTicketsAsync(ticket.Id);
        UiHelper.Info($"Đã lập phiếu mượn #{ticket.Id} với {bookIds.Count} cuốn sách.");
    });

    private async void btnReturn_Click(object? sender, EventArgs e) => await RunAsync(async () =>
    {
        if (SelectedDetail is not BorrowDetail d)
            throw new BusinessException("Vui lòng chọn một cuốn sách trong chi tiết phiếu để trả.");
        if (!UiHelper.Confirm($"Xác nhận nhận trả sách \"{d.Book?.Title}\"?")) return;

        int ticketId = d.TicketId;
        await _service.ReturnBookAsync(d.Id, txtCondition.Text);
        txtCondition.Clear();

        await LoadBooksAsync();
        await LoadTicketsAsync(ticketId);
    });
}
