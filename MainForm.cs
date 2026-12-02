using LibraryApp.Data;
using LibraryApp.Models;
using LibraryApp.Services;

namespace LibraryApp;

// Tầng Presentation: chỉ lấy dữ liệu từ form, gọi Service, hiển thị kết quả.
public partial class MainForm : Form
{
    private readonly BookService _service = new();
    private readonly DataExchangeService _exchange = new();
    private bool _ready;     // chỉ true sau khi tải xong dữ liệu lần đầu
    private BookCard? _selectedCard;   // thẻ sách đang được chọn
    private byte[]? _cover;            // ảnh bìa đang hiển thị trong form (null = chưa có)

    // true khi người dùng bấm "Đăng xuất" (Program sẽ mở lại màn hình đăng nhập)
    public bool LoggedOut { get; private set; }

    public MainForm()
    {
        InitializeComponent();
        var user = Session.CurrentUser;
        lblUser.Text = user == null ? "" : $"Đăng nhập: {user.FullName} ({user.Username})";
    }

    private Book? SelectedBook => _selectedCard?.Book;

    private async void MainForm_Load(object? sender, EventArgs e) => await RunAsync(async () =>
    {
        await Task.Run(Db.EnsureSchema);   // thêm cột ảnh bìa nếu database cũ chưa có
        await ReloadAllAsync();
    });

    // Tải lại thể loại (ô chọn + bộ lọc) rồi tải sách.
    private async Task ReloadAllAsync()
    {
        _ready = false;
        var cats = await _service.GetCategoriesAsync();
        cboCategory.DataSource = cats.ToList();
        cboCategory.SelectedIndex = -1;
        lstFilter.DataSource = new List<Category> { new() { Id = 0, Name = "Tất cả" } }.Concat(cats).ToList();
        lstFilter.SelectedIndex = 0;
        _ready = true;
        await LoadBooksAsync();
    }

    private async Task LoadBooksAsync()
    {
        int? catId = lstFilter.SelectedValue as int?;
        var books = await _service.SearchAsync(txtSearch.Text, catId);

        // Sắp xếp bằng LINQ
        books = cboSort.SelectedIndex switch
        {
            1 => books.OrderByDescending(b => b.Title).ToList(),
            2 => books.OrderByDescending(b => b.Available).ThenBy(b => b.Title).ToList(),
            3 => books.OrderByDescending(b => b.Id).ToList(),
            _ => books
        };

        ShowBooks(books);
        lblCount.Text = $"Hiển thị {books.Count} cuốn sách";
    }

    // Dựng lại danh sách thẻ sách.
    private void ShowBooks(IEnumerable<Book> books)
    {
        SelectCard(null);
        flowBooks.SuspendLayout();
        var old = flowBooks.Controls.Cast<Control>().ToList();
        flowBooks.Controls.Clear();
        foreach (var c in old) c.Dispose();

        var cards = books.Select(b =>
        {
            var card = new BookCard(b);
            card.Click += BookCard_Click;
            return card;
        }).ToArray();
        flowBooks.Controls.AddRange(cards);
        flowBooks.ResumeLayout(true);
        flowBooks.AutoScrollPosition = Point.Empty;   // cuộn về đầu danh sách
    }

    private void BookCard_Click(object? sender, EventArgs e) => SelectCard(sender as BookCard);

    // Chọn một thẻ (hoặc bỏ chọn nếu null) và đổ thông tin sang form bên phải.
    private void SelectCard(BookCard? card)
    {
        if (_selectedCard != null && !_selectedCard.IsDisposed) _selectedCard.Selected = false;
        _selectedCard = card;
        if (card == null) return;

        card.Selected = true;
        var b = card.Book;
        txtTitle.Text = b.Title;
        txtAuthor.Text = b.Author;
        txtDescription.Text = b.Description ?? "";
        cboCategory.SelectedValue = b.CategoryId;
        txtQuantity.Text = b.Quantity.ToString();
        SetCover(b.CoverImage);
    }

    // ===== Ảnh bìa =====
    private void SetCover(byte[]? data)
    {
        _cover = data;
        var old = picCover.Image;
        picCover.Image = ImageHelper.FromBytes(data);
        old?.Dispose();
    }

    private async void btnPickCover_Click(object? sender, EventArgs e)
    {
        using var dlg = new OpenFileDialog
        {
            Title = "Chọn ảnh bìa",
            Filter = "Ảnh (*.jpg;*.jpeg;*.png;*.bmp;*.gif)|*.jpg;*.jpeg;*.png;*.bmp;*.gif"
        };
        if (dlg.ShowDialog(this) != DialogResult.OK) return;
        await RunAsync(async () => SetCover(await Task.Run(() => ImageHelper.LoadAsCover(dlg.FileName))));
    }

    private void btnRemoveCover_Click(object? sender, EventArgs e) => SetCover(null);

    // Bọc mọi thao tác: hiện loading, tắt nút, bắt lỗi nghiệp vụ & lỗi kết nối.
    private Task RunAsync(Func<Task> action) => UiHelper.RunAsync(action, SetBusy);

    private void SetBusy(bool busy)
    {
        progress.Visible = busy;
        lblStatus.Text = busy ? "Đang xử lý..." : "Sẵn sàng";
        UseWaitCursor = busy;
        foreach (var b in new[] { btnAdd, btnUpdate, btnDelete, btnClear, btnSearch,
                                  btnPickCover, btnRemoveCover,
                                  btnBorrow, btnReaders, btnCategories, btnStats, btnExport, btnImport, btnLogout })
            b.Enabled = !busy;
    }

    private Book ReadForm(int id = 0)
    {
        if (!int.TryParse(txtQuantity.Text.Trim(), out int qty))
            throw new BusinessException("Số lượng phải là số nguyên.");
        return new Book
        {
            Id = id,
            Title = txtTitle.Text,
            Author = txtAuthor.Text,
            Description = txtDescription.Text,
            CategoryId = cboCategory.SelectedValue as int? ?? 0,
            Quantity = qty,
            CoverImage = _cover
        };
    }

    private void ClearForm()
    {
        SelectCard(null);
        txtTitle.Clear(); txtAuthor.Clear(); txtQuantity.Clear(); txtDescription.Clear();
        cboCategory.SelectedIndex = -1;
        SetCover(null);
    }

    private async void Filter_Changed(object? sender, EventArgs e)
    {
        if (!_ready) return;
        await RunAsync(LoadBooksAsync);
    }

    private async void btnSearch_Click(object? sender, EventArgs e) => await RunAsync(LoadBooksAsync);

    private async void txtSearch_KeyDown(object? sender, KeyEventArgs e)
    {
        if (e.KeyCode != Keys.Enter) return;
        e.SuppressKeyPress = true;   // không phát tiếng "ding" của Windows
        await RunAsync(LoadBooksAsync);
    }

    private async void btnAdd_Click(object? sender, EventArgs e) => await RunAsync(async () =>
    {
        await _service.AddAsync(ReadForm());
        ClearForm();
        await LoadBooksAsync();
        UiHelper.Info("Đã thêm sách.");
    });

    private async void btnUpdate_Click(object? sender, EventArgs e) => await RunAsync(async () =>
    {
        if (SelectedBook is not Book selected)
            throw new BusinessException("Vui lòng chọn sách cần sửa.");
        await _service.UpdateAsync(ReadForm(selected.Id));
        await LoadBooksAsync();
        UiHelper.Info("Đã cập nhật sách.");
    });

    private async void btnDelete_Click(object? sender, EventArgs e) => await RunAsync(async () =>
    {
        if (SelectedBook is not Book selected)
            throw new BusinessException("Vui lòng chọn sách cần xóa.");
        if (!UiHelper.Confirm($"Xóa sách \"{selected.Title}\"?")) return;
        await _service.DeleteAsync(selected.Id);
        ClearForm();
        await LoadBooksAsync();
    });

    private void btnClear_Click(object? sender, EventArgs e) => ClearForm();

    // ===== Điều hướng sang các màn hình quản lý =====
    private async void btnBorrow_Click(object? sender, EventArgs e)
    {
        using (var f = new BorrowForm()) f.ShowDialog(this);
        await RunAsync(LoadBooksAsync);           // số lượng khả dụng có thể đã đổi
    }

    private void btnReaders_Click(object? sender, EventArgs e)
    {
        using var f = new ReadersForm();
        f.ShowDialog(this);
    }

    private async void btnCategories_Click(object? sender, EventArgs e)
    {
        using (var f = new CategoriesForm()) f.ShowDialog(this);
        await RunAsync(ReloadAllAsync);           // thể loại có thể đã đổi
    }

    private void btnStats_Click(object? sender, EventArgs e)
    {
        using var f = new StatsForm();
        f.ShowDialog(this);
    }

    // ===== Xuất / nhập JSON =====
    private async void btnExport_Click(object? sender, EventArgs e)
    {
        using var dlg = new SaveFileDialog { Filter = "JSON (*.json)|*.json", FileName = "books.json" };
        if (dlg.ShowDialog(this) != DialogResult.OK) return;
        await RunAsync(async () =>
        {
            int n = await _exchange.ExportBooksAsync(dlg.FileName);
            UiHelper.Info($"Đã xuất {n} cuốn sách ra file:\n{dlg.FileName}");
        });
    }

    private async void btnImport_Click(object? sender, EventArgs e)
    {
        using var dlg = new OpenFileDialog { Filter = "JSON (*.json)|*.json" };
        if (dlg.ShowDialog(this) != DialogResult.OK) return;
        await RunAsync(async () =>
        {
            var (added, skipped) = await _exchange.ImportBooksAsync(dlg.FileName);
            await ReloadAllAsync();
            UiHelper.Info($"Nhập xong: thêm {added} cuốn, bỏ qua {skipped} dòng (trùng hoặc dữ liệu sai).");
        });
    }

    // ===== Đăng xuất =====
    private void btnLogout_Click(object? sender, EventArgs e)
    {
        if (!UiHelper.Confirm("Đăng xuất khỏi hệ thống?")) return;
        Session.CurrentUser = null;
        LoggedOut = true;
        Close();
    }
}
