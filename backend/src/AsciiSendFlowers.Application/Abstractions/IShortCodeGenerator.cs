namespace AsciiSendFlowers.Application.Abstractions;

public interface IShortCodeGenerator
{
    string Generate(int length = 6);
}
