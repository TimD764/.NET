using System.Globalization;
using BankSystem.Services.Helpers;

namespace BankSystem.Services.Generators;

public sealed class BasedOnTickUniqueNumberGenerator : IUniqueNumberGenerator
{
    private readonly DateTime startingPoint;

    public BasedOnTickUniqueNumberGenerator(DateTime startingPoint)
    {
        this.startingPoint = startingPoint;
    }

    public string Generate()
    {
        var elapsedTicks = DateTime.Now.Ticks - this.startingPoint.Ticks;
        return elapsedTicks.ToString(CultureInfo.InvariantCulture).GenerateHash();
    }
}

