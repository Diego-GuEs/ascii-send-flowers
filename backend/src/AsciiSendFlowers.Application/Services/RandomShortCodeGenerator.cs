using System.Security.Cryptography;
using AsciiSendFlowers.Application.Abstractions;

namespace AsciiSendFlowers.Application.Services;

public sealed class RandomShortCodeGenerator : IShortCodeGenerator
{
    private const string Alphabet = "abcdefghijkmnpqrstuvwxyz23456789";

    public string Generate(int length = 6)
    {
        if (length <= 0)
            throw new ArgumentOutOfRangeException(nameof(length), "La longitud debe ser mayor que cero.");

        return RandomNumberGenerator.GetString(Alphabet, length);
    }
}
