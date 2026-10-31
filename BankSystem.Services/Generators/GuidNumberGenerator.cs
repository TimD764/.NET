using BankSystem.Services.Helpers;

namespace BankSystem.Services.Generators;

public sealed class GuidNumberGenerator : IUniqueNumberGenerator
{
    public string Generate()
    {
        return Guid.NewGuid().ToString("N").GenerateHash();
    }
}

