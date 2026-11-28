namespace CreigPlay.Core.Models;

public sealed record PkceChallengePair(string CodeVerifier, string CodeChallenge, string Method = "S256");
