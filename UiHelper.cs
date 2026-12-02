using LibraryApp.Services;

namespace LibraryApp;

// Dùng chung cho các form: hiện trạng thái đang xử lý + báo lỗi dễ hiểu.
public static class UiHelper
{
    public static async Task RunAsync(Func<Task> action, Action<bool>? setBusy = null)
    {
        setBusy?.Invoke(true);
        try { await action(); }
        catch (BusinessException ex)
        {
            MessageBox.Show(ex.Message, "Không hợp lệ", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
        catch (Exception ex)
        {
            MessageBox.Show("Lỗi kết nối hoặc truy cập cơ sở dữ liệu.\n" + ex.Message,
                "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
        finally { setBusy?.Invoke(false); }
    }

    public static bool Confirm(string message)
        => MessageBox.Show(message, "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes;

    public static void Info(string message)
        => MessageBox.Show(message, "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);

    // DataGridView tự chọn dòng đầu tiên sau khi gán dữ liệu -> bỏ chọn để form bên cạnh không bị điền sẵn.
    public static void Deselect(DataGridView grid)
    {
        grid.ClearSelection();
        grid.CurrentCell = null;
    }

    // Dòng đang được chọn trong lưới (hoặc null).
    public static T? SelectedItem<T>(DataGridView grid) where T : class
        => grid.SelectedRows.Count > 0 ? grid.SelectedRows[0].DataBoundItem as T : null;
}
