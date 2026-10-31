using BankSystem.EF.Entities;
using BankSystem.Services.Models;

namespace BankSystem.Services.Services;

public sealed class AccountService : BaseService
{
    public AccountService(BankContext bankContext)
        : base(bankContext)
    {
    }

    public IReadOnlyList<BankAccountFullInfoModel> GetBankAccountsFullInfo()
    {
        return this.Context.BankAccounts
            .Select(bankAccount => new BankAccountFullInfoModel
            {
                BankAccountId = bankAccount.Id,
                FirstName = bankAccount.AccountOwner.FirstName,
                LastName = bankAccount.AccountOwner.LastName,
                AccountNumber = bankAccount.Number,
                Balance = bankAccount.Balance,
                CurrencyCode = bankAccount.CurrencyCode.CurrenciesCode,
                BonusPoints = bankAccount.BonusPoints,
            })
            .ToList();
    }
}
