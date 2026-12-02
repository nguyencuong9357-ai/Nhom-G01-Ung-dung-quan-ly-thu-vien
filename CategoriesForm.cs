using LibraryApp.Models;
using LibraryApp.Services;

namespace LibraryApp;

public partial class CategoriesForm : Form
{
    private readonly CategoryService _service = new();
    private bool _binding;

    public CategoriesForm() => InitializeComponent();

    private Category? Selected => UiHelper.SelectedItem<Category>(gridCategories);

    private void SetBusy(bool busy)
    {
        tblMain.Enabled = !busy;
        UseWaitCursor = busy;
    }

    private Task RunAsync(Func<Task> action) => UiHelper.RunAsync(action, SetBusy);

    private async void CategoriesForm_Load(object? sender, EventArgs e) => await RunAsync(LoadAsync);

    private async Task LoadAsync()
    {
        var list = await _service.GetAllAsync();
        _binding = true;
        gridCategories.DataSource = list;
        UiHelper.Deselect(gridCategories);
        _binding = false;
    }

    private void gridCategories_SelectionChanged(object? sender, EventArgs e)
    {
        if (_binding || Selected is not Category c) return;
        txtName.Text = c.Name;
    }

    private async void btnAdd_Click(object? sender, EventArgs e) => await RunAsync(async () =>
    {
        await _service.AddAsync(txtName.Text);
        txtName.Clear();
        await LoadAsync();
        UiHelper.Info("Đã thêm thể loại.");
    });

    private async void btnUpdate_Click(object? sender, EventArgs e) => await RunAsync(async () =>
    {
        if (Selected is not Category c)
            throw new BusinessException("Vui lòng chọn thể loại cần sửa.");
        await _service.UpdateAsync(c.Id, txtName.Text);
        await LoadAsync();
        UiHelper.Info("Đã cập nhật thể loại.");
    });

    private async void btnDelete_Click(object? sender, EventArgs e) => await RunAsync(async () =>
    {
        if (Selected is not Category c)
            throw new BusinessException("Vui lòng chọn thể loại cần xóa.");
        if (!UiHelper.Confirm($"Xóa thể loại \"{c.Name}\"?")) return;
        await _service.DeleteAsync(c.Id);
        txtName.Clear();
        await LoadAsync();
    });

    private void btnClear_Click(object? sender, EventArgs e)
    {
        UiHelper.Deselect(gridCategories);
        txtName.Clear();
    }
}
