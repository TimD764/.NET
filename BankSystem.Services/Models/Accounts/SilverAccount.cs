using System.Globalization;
using BankSystem.Services.Generators;

namespace BankSystem.Services.Models.Accounts;

public sealed class SilverAccount : BankAccount
{
    public const int SilverDepositCostPerPoint = 5;
    public const int SilverWithdrawCostPerPoint = 2;
    public const int SilverBalanceCostPerPoint = 100;

    public SilverAccount(AccountOwner owner, string currencyCode, IUniqueNumberGenerator uniqueNumberGenerator)
        : base(owner, currencyCode, uniqueNumberGenerator)
    {
    }

    public SilverAccount(AccountOwner owner, string currencyCode, Func<string> numberGenerator)
        : base(owner, currencyCode, numberGenerator)
    {
    }

    public SilverAccount(AccountOwner owner, string currencyCode, IUniqueNumberGenerator uniqueNumberGenerator, decimal initialBalance)
        : base(owner, currencyCode, uniqueNumberGenerator, initialBalance)
    {
    }

    public SilverAccount(AccountOwner owner, string currencyCode, Func<string> numberGenerator, decimal initialBalance)
        : base(owner, currencyCode, numberGenerator, initialBalance)
    {
    }

    public override decimal Overdraft => 2m * this.BonusPoints;

    protected override int CalculateDepositRewardPoints(decimal amount)
    {
        var balance = this.Balance;
        return Math.Max((int)Math.Floor((balance / SilverBalanceCostPerPoint) + (amount / SilverDepositCostPerPoint)), 0);
    }

    protected override int CalculateWithdrawRewardPoints(decimal amount)
    {
        var balance = this.Balance;
        return Math.Max((int)Math.Floor((balance / SilverBalanceCostPerPoint) + (Math.Abs(amount) / SilverWithdrawCostPerPoint)), 0);
    }
}

