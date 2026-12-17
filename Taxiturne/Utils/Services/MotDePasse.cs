using System.Security.Cryptography;

namespace Taxiturne.Services;

public static class MotDePasse
{
    public const string Prefixe = "pbkdf2-v1:";
    private const int TailleSel = 16;
    private const int TailleCle = 32;

    public static string Hacher(string secret)
    {
        var sel = RandomNumberGenerator.GetBytes(TailleSel);
        var cle = Deriver(secret, sel);
        return Prefixe + Convert.ToBase64String([.. sel, .. cle]);
    }

    public static bool Verifier(string secret, string empreinte)
    {
        Span<byte> donnees = stackalloc byte[TailleSel + TailleCle];
        if (!empreinte.StartsWith(Prefixe, StringComparison.Ordinal) ||
            !Convert.TryFromBase64String(empreinte[Prefixe.Length..], donnees, out var taille) ||
            taille != donnees.Length)
            return false;

        var cle = Deriver(secret, donnees[..TailleSel]);
        return CryptographicOperations.FixedTimeEquals(cle, donnees[TailleSel..]);
    }

    private static byte[] Deriver(string secret, ReadOnlySpan<byte> sel) =>
        Rfc2898DeriveBytes.Pbkdf2(secret, sel, 600_000, HashAlgorithmName.SHA256, TailleCle);
}
