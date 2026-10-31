namespace BankSystem.Services.Models;

public sealed class BankAccountFullInfoModel
{
    public int BankAccountId { get; set; }

    public string FirstName { get; set; } = string.Empty;

    public string LastName { get; set; } = string.Empty;

    public string AccountNumber { get; set; } = string.Empty;

    public decimal Balance { get; set; }

    public string CurrencyCode { get; set; } = string.Empty;

    public int BonusPoints { get; set; }
}
