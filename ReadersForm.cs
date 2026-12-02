using LibraryApp.Models;
using LibraryApp.Services;

namespace LibraryApp;

public partial class ReadersForm : Form
{
    private readonly ReaderService _service = new();
    private bool _binding;

    public ReadersForm() => InitializeComponent();

    private Reader? Selected => UiHelper.SelectedItem<Reader>(gridReaders);

    private void SetBusy(bool busy)
    {
        tblMain.Enabled = !busy;
        UseWaitCursor = busy;
    }

    private Task RunAsync(Func<Task> action) => UiHelper.RunAsync(action, SetBusy);

    private async void ReadersForm_Load(object? sender, EventArgs e) => await RunAsync(LoadAsync);

    private async Task LoadAsync()
    {
        var list = await _service.SearchAsync(txtSearch.Text);
        _binding = true;
        gridReaders.DataSource = list;
        UiHelper.Deselect(gridReaders);
        _binding = false;
    }

    private async void btnSearch_Click(object? sender, EventArgs e) => await RunAsync(LoadAsync);

    private async void txtSearch_KeyDown(object? sender, KeyEventArgs e)
    {
        if (e.KeyCode != Keys.Enter) return;
        e.SuppressKeyPress = true;
        await RunAsync(LoadAsync);
    }

    private Reader ReadForm(int id = 0) => new()
    {
        Id = id,
        CardNumber = txtCard.Text,
        FullName = txtName.Text,
        Phone = txtPhone.Text,
        Email = txtEmail.Text
    };

    private void ClearForm()
    {
        UiHelper.Deselect(gridReaders);
        txtCard.Clear(); txtName.Clear(); txtPhone.Clear(); txtEmail.Clear();
    }

    private void gridReaders_SelectionChanged(object? sender, EventArgs e)
    {
        if (_binding || Selected is not Reader r) return;
        txtCard.Text = r.CardNumber;
        txtName.Text = r.FullName;
        txtPhone.Text = r.Phone ?? "";
        txtEmail.Text = r.Email ?? "";
    }

    private async void btnAdd_Click(object? sender, EventArgs e) => await RunAsync(async () =>
    {
        await _service.AddAsync(ReadForm());
        ClearForm();
        await LoadAsync();
        UiHelper.Info("Đã thêm độc giả.");
    });

    private async void btnUpdate_Click(object? sender, EventArgs e) => await RunAsync(async () =>
    {
        if (Selected is not Reader r)
            throw new BusinessException("Vui lòng chọn độc giả cần sửa.");
        await _service.UpdateAsync(ReadForm(r.Id));
        await LoadAsync();
        UiHelper.Info("Đã cập nhật độc giả.");
    });

    private async void btnDelete_Click(object? sender, EventArgs e) => await RunAsync(async () =>
    {
        if (Selected is not Reader r)
            throw new BusinessException("Vui lòng chọn độc giả cần xóa.");
        if (!UiHelper.Confirm($"Xóa độc giả \"{r.FullName}\"?")) return;
        await _service.DeleteAsync(r.Id);
        ClearForm();
        await LoadAsync();
    });

    private void btnClear_Click(object? sender, EventArgs e) => ClearForm();
}
