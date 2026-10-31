using System.Globalization;
using BankSystem.Services.Helpers;
using BankSystem.Services.Models.Accounts;

namespace BankSystem.Services.Models;

public sealed class AccountOwner
{
    private List<BankAccount> accounts = new();

    public AccountOwner(string firstName, string lastName, string email)
    {
        this.FirstName = firstName;
        this.LastName = lastName;
        this.Email = email;
    }

    public string FirstName
    {
        get => this.firstName;
        set
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                throw new ArgumentException("First name cannot be null, empty or whitespace.", nameof(value));
            }

            this.firstName = value;
        }
    }

    public string LastName
    {
        get => this.lastName;
        set
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                throw new ArgumentException("Last name cannot be null, empty or whitespace.", nameof(value));
            }

            this.lastName = value;
        }
    }

    public string Email
    {
        get => this.email;
        set
        {
            if (string.IsNullOrWhiteSpace(value) || !value.IsEmailValid())
            {
                throw new ArgumentException("Email is not valid.", nameof(value));
            }

            this.email = value;
        }
    }

    public override string ToString()
    {
        return string.Format(CultureInfo.InvariantCulture, "{0} {1}, {2}.", this.FirstName, this.LastName, this.Email);
    }

    public void Add(BankAccount account)
    {
        ArgumentNullException.ThrowIfNull(account);
        this.accounts.Add(account);
    }

    public IList<BankAccount> Accounts() => this.accounts;

    private string firstName;
    private string lastName;
    private string email;
}

