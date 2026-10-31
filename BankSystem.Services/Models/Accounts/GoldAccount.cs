using System.Globalization;
using BankSystem.Services.Generators;

namespace BankSystem.Services.Models.Accounts;

public sealed class GoldAccount : BankAccount
{
    public const int GoldDepositCostPerPoint = 10;
    public const int GoldWithdrawCostPerPoint = 5;
    public const int GoldBalanceCostPerPoint = 5;

    public GoldAccount(AccountOwner owner, string currencyCode, IUniqueNumberGenerator uniqueNumberGenerator)
        : base(owner, currencyCode, uniqueNumberGenerator)
    {
    }

    public GoldAccount(AccountOwner owner, string currencyCode, Func<string> numberGenerator)
        : base(owner, currencyCode, numberGenerator)
    {
    }

    public GoldAccount(AccountOwner owner, string currencyCode, IUniqueNumberGenerator uniqueNumberGenerator, decimal initialBalance)
        : base(owner, currencyCode, uniqueNumberGenerator, initialBalance)
    {
    }

    public GoldAccount(AccountOwner owner, string currencyCode, Func<string> numberGenerator, decimal initialBalance)
        : base(owner, currencyCode, numberGenerator, initialBalance)
    {
    }

    public override decimal Overdraft => 3m * this.BonusPoints;

    protected override int CalculateDepositRewardPoints(decimal amount)
    {
        var balance = this.Balance;
        return Math.Max((int)Math.Ceiling((balance / GoldBalanceCostPerPoint) + (amount / GoldDepositCostPerPoint)), 0);
    }

    protected override int CalculateWithdrawRewardPoints(decimal amount)
    {
        var balance = this.Balance;
        return Math.Max((int)Math.Ceiling((balance / GoldBalanceCostPerPoint) + (Math.Abs(amount) / GoldWithdrawCostPerPoint)), 0);
    }
}

