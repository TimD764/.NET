using BankSystem.EF.Entities;
using BankSystem.Services.Models;

namespace BankSystem.Services.Services;

public sealed class OwnerService : BaseService
{
    public OwnerService(BankContext bankContext)
        : base(bankContext)
    {
    }

    public IReadOnlyList<AccountOwnerTotalBalanceModel> GetAccountOwnersTotalBalance()
    {
        return this.Context.BankAccounts
            .GroupBy(bankAccount => new { bankAccount.AccountOwnerId, bankAccount.AccountOwner.FirstName, bankAccount.AccountOwner.LastName, bankAccount.CurrencyCodeId, bankAccount.CurrencyCode.CurrenciesCode })
            .Select(group => new AccountOwnerTotalBalanceModel
            {
                AccountOwnerId = group.Key.AccountOwnerId,
                FirstName = group.Key.FirstName,
                LastName = group.Key.LastName,
                CurrencyCode = group.Key.CurrenciesCode,
                Total = group.Sum(item => item.Balance),
            })
            .OrderByDescending(item => item.Total)
            .ToList();
    }
}
