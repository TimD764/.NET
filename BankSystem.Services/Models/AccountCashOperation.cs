using System.Globalization;

namespace BankSystem.Services.Models;

public sealed class AccountCashOperation
{
    public AccountCashOperation(decimal amount, DateTime date, string note)
    {
        this.Amount = amount;
        this.Date = date;
        this.Note = note ?? string.Empty;
    }

    public decimal Amount { get; }

    public DateTime Date { get; }

    public string Note { get; }

    public override string ToString()
    {
        string action = this.Amount < 0 ? "Debited from account" : "Credited to account";
        return string.Format(
            CultureInfo.InvariantCulture,
            "{0} {1} : {2} {3}.",
            this.Date.ToString("MM/dd/yyyy HH:mm:ss", CultureInfo.InvariantCulture),
            this.Note,
            action,
            this.Amount.ToString(CultureInfo.InvariantCulture));
    }
}

