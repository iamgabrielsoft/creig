using CreigPlay.Core.Models;
using Xunit;

namespace CreigPlay.Core.Tests;

public sealed class PkceChallengePairTests
{
    [Fact]
    public void DefaultMethod_IsS256()
    {
        var pair = new PkceChallengePair("verifier-value", "challenge-value");
        Assert.Equal("S256", pair.Method);
        Assert.Equal("verifier-value", pair.CodeVerifier);
        Assert.Equal("challenge-value", pair.CodeChallenge);
    }
}
