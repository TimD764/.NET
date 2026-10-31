namespace BankSystem.Services.Models;

public sealed class AccountOwnerTotalBalanceModel
{
    public int AccountOwnerId { get; set; }

    public string FirstName { get; set; } = string.Empty;

    public string LastName { get; set; } = string.Empty;

    public string CurrencyCode { get; set; } = string.Empty;

    public decimal Total { get; set; }
}
