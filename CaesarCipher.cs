using System;
using System.Text;

public class CaesarCipher
{
    private readonly string _alphabet;
    private readonly int _N;
    private readonly int _shift;

    public CaesarCipher(int shift, string alphabet = Alphabet.RUS)
    {
        _alphabet = alphabet;
        _N = alphabet.Length;
        _shift = ((shift % _N) + _N) % _N;
    }

    private char ShiftChar(char c, int shift)
    {
        int idx = _alphabet.IndexOf(c);
        if (idx < 0) return c;
        int newIndex = (idx + shift) % _N;
        return _alphabet[newIndex];
    }

    public string Encrypt(string text)
    {
        if (text == null) return null;
        text = text.ToUpperInvariant();
        var sb = new StringBuilder(text.Length);
        foreach (char ch in text)
            sb.Append(ShiftChar(ch, _shift));
        return sb.ToString();
    }

    public string Decrypt(string text)
    {
        if (text == null) return null;
        text = text.ToUpperInvariant();
        var sb = new StringBuilder(text.Length);
        foreach (char ch in text)
            sb.Append(ShiftChar(ch, _N - _shift));
        return sb.ToString();
    }
}