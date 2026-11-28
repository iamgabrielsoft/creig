using System.IO.Compression;
using System.Text;

namespace CreigPlay.Lyrics.Parsers.Krc;

public static class KrcDecryptor
{
    private static readonly byte[] Magic = "krc1"u8.ToArray();
    private static readonly byte[] Key =
    [
        0x40, 0x47, 0x61, 0x77, 0x5E, 0x32, 0x74, 0x47,
        0x51, 0x36, 0x31, 0x2D, 0xCE, 0xD2, 0x6E, 0x69
    ];

    public static bool TryDecryptBase64(string? base64, out string plainText)
    {
        plainText = string.Empty;
        if (string.IsNullOrWhiteSpace(base64))
            return false;

        try
        {
            var bytes = Convert.FromBase64String(base64.Trim());
            return TryDecrypt(bytes, out plainText);
        }
        catch (FormatException)
        {
            return false;
        }
    }

    public static bool TryDecrypt(ReadOnlySpan<byte> payload, out string plainText)
    {
        plainText = string.Empty;
        if (payload.Length <= Magic.Length || !payload[..Magic.Length].SequenceEqual(Magic))
            return false;

        var encrypted = payload[Magic.Length..];
        var decrypted = new byte[encrypted.Length];
        for (var i = 0; i < encrypted.Length; i++)
            decrypted[i] = (byte)(encrypted[i] ^ Key[i % Key.Length]);

        try
        {
            using var input = new MemoryStream(decrypted);
            using var zlib = new ZLibStream(input, CompressionMode.Decompress);
            using var reader = new StreamReader(zlib, Encoding.UTF8, detectEncodingFromByteOrderMarks: true);
            plainText = reader.ReadToEnd();
            return true;
        }
        catch (InvalidDataException)
        {
            return false;
        }
    }
}
