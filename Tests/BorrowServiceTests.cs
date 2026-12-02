using LibraryApp.Data;
using LibraryApp.Services;

namespace LibraryApp.Tests;

// Các test cho 3 quy tắc nghiệp vụ bắt buộc của đề G01 + các trường hợp lỗi.
public class BorrowServiceTests : TestBase
{
    private readonly BorrowService _svc = new();
    private static DateTime Today => DateTime.Today;

    [Fact] // TC01
    public async Task CreateTicket_Valid_DecreasesAvailable()
    {
        var t = await _svc.CreateTicketAsync(1, Today, Today.AddDays(14), new[] { 1, 2 });

        Assert.True(t.Id > 0);
        Assert.Equal(2, t.Details.Count);
        Assert.Equal(2, AvailableOf(1));
        Assert.Equal(2, AvailableOf(2));
    }

    [Fact] // TC02 - quy tắc 1
    public async Task CreateTicket_BookOutOfStock_Throws()
    {
        var ex = await Assert.ThrowsAsync<BusinessException>(
            () => _svc.CreateTicketAsync(1, Today, Today.AddDays(7), new[] { 5 }));
        Assert.Contains("đã hết", ex.Message);
        Assert.Equal(0, AvailableOf(5));
    }

    [Fact] // TC03 - quy tắc 2
    public async Task CreateTicket_ExceedsThreeUnreturned_Throws()
    {
        await _svc.CreateTicketAsync(1, Today, Today.AddDays(7), new[] { 1, 2 });   // đang giữ 2

        var ex = await Assert.ThrowsAsync<BusinessException>(
            () => _svc.CreateTicketAsync(1, Today, Today.AddDays(7), new[] { 3, 4 })); // +2 = 4 > 3
        Assert.Contains("tối đa 3", ex.Message);
        Assert.Equal(3, AvailableOf(3)); // không bị trừ vì giao dịch bị hoàn tác
    }

    [Fact] // TC04 - quy tắc 2 (biên)
    public async Task CreateTicket_ExactlyThree_Succeeds_ThenFourthFails()
    {
        await _svc.CreateTicketAsync(1, Today, Today.AddDays(7), new[] { 1, 2, 3 });

        await Assert.ThrowsAsync<BusinessException>(
            () => _svc.CreateTicketAsync(1, Today, Today.AddDays(7), new[] { 4 }));
    }

    [Fact] // TC05
    public async Task CreateTicket_NoBooks_Throws()
    {
        await Assert.ThrowsAsync<BusinessException>(
            () => _svc.CreateTicketAsync(1, Today, Today.AddDays(7), Array.Empty<int>()));
    }

    [Fact] // TC06
    public async Task CreateTicket_DueBeforeBorrow_Throws()
    {
        var ex = await Assert.ThrowsAsync<BusinessException>(
            () => _svc.CreateTicketAsync(1, Today, Today.AddDays(-1), new[] { 1 }));
        Assert.Contains("Hạn trả", ex.Message);
    }

    [Fact] // TC07
    public async Task CreateTicket_ReaderNotFound_Throws()
    {
        var ex = await Assert.ThrowsAsync<BusinessException>(
            () => _svc.CreateTicketAsync(999, Today, Today.AddDays(7), new[] { 1 }));
        Assert.Contains("không tồn tại", ex.Message);
    }

    [Fact] // TC08 - quy tắc 3
    public async Task ReturnBook_IncreasesAvailable_AndSetsReturnDate()
    {
        var t = await _svc.CreateTicketAsync(1, Today, Today.AddDays(7), new[] { 1 });
        Assert.Equal(2, AvailableOf(1));

        await _svc.ReturnBookAsync(t.Details[0].Id, "Nguyên vẹn");

        Assert.Equal(3, AvailableOf(1));
        using var db = Db.Create();
        Assert.NotNull(db.BorrowDetails.Find(t.Details[0].Id)!.ReturnDate);
    }

    [Fact] // TC09 - quy tắc 3
    public async Task ReturnBook_Twice_Throws_AndDoesNotIncreaseAgain()
    {
        var t = await _svc.CreateTicketAsync(1, Today, Today.AddDays(7), new[] { 1 });
        int detailId = t.Details[0].Id;
        await _svc.ReturnBookAsync(detailId, null);

        var ex = await Assert.ThrowsAsync<BusinessException>(() => _svc.ReturnBookAsync(detailId, null));
        Assert.Contains("không thể trả hai lần", ex.Message);
        Assert.Equal(3, AvailableOf(1));
    }

    [Fact] // TC10
    public async Task ReturnBook_NotFound_Throws()
    {
        await Assert.ThrowsAsync<BusinessException>(() => _svc.ReturnBookAsync(999, null));
    }

    [Fact] // TC11 - event/delegate
    public async Task CreateTicket_RaisesTicketCreatedEvent()
    {
        int raisedId = 0;
        _svc.TicketCreated += t => raisedId = t.Id;

        var ticket = await _svc.CreateTicketAsync(2, Today, Today.AddDays(7), new[] { 1 });

        Assert.Equal(ticket.Id, raisedId);
    }

    [Fact] // TC12 - tìm phiếu theo độc giả
    public async Task SearchTickets_ByReaderName_ReturnsOnlyThatReader()
    {
        await _svc.CreateTicketAsync(1, Today, Today.AddDays(7), new[] { 1 });
        await _svc.CreateTicketAsync(2, Today, Today.AddDays(7), new[] { 2 });

        var result = await _svc.SearchTicketsAsync("Two", false);

        Assert.Single(result);
        Assert.Equal("Reader Two", result[0].Reader!.FullName);
    }
}
