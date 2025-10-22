using System;
using System.Text;

public class SubstitutionCipher
{
    private readonly string _alphabet;
    private readonly string _permutation;

    public SubstitutionCipher(string permutation, string alphabet = Alphabet.RUS)
    {
        _alphabet = alphabet;
        _permutation = permutation.ToUpperInvariant();
        if (_permutation.Length != _alphabet.Length)
            throw new ArgumentException("Перестановка должна быть той же длины, что и алфавит.");
    }

    public static string CreateRandomPermutation(string alphabet = Alphabet.RUS)
    {
        var rng = new Random();
        var arr = alphabet.ToCharArray();
        for (int i = arr.Length - 1; i > 0; i--)
        {
            int j = rng.Next(i + 1);
            (arr[i], arr[j]) = (arr[j], arr[i]);
        }
        return new string(arr);
    }

    public string Encrypt(string text)
    {
        if (text == null) return null;
        text = text.ToUpperInvariant();
        var sb = new StringBuilder(text.Length);
        foreach (char ch in text)
        {
            int idx = _alphabet.IndexOf(ch);
            sb.Append(idx >= 0 ? _permutation[idx] : ch);
        }
        return sb.ToString();
    }

    public string Decrypt(string text)
    {
        if (text == null) return null;
        text = text.ToUpperInvariant();
        var sb = new StringBuilder(text.Length);
        foreach (char ch in text)
        {
            int idx = _permutation.IndexOf(ch);
            sb.Append(idx >= 0 ? _alphabet[idx] : ch);
        }
        return sb.ToString();
    }
}