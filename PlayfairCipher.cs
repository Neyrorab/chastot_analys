using System;
using System.Collections.Generic;
using System.Text;

public class PlayfairCipher
{
    private const string ALPHABET = Alphabet.LAT; // 25 букв
    private readonly char[,] square = new char[5, 5];

    public PlayfairCipher(string keyword)
    {
        string keyStream = BuildKeyStream(keyword);
        int index = 0;
        for (int i = 0; i < 5; i++)
            for (int j = 0; j < 5; j++)
                square[i, j] = keyStream[index++];
    }

    private static string NormalizeLatin(string s)
    {
        if (s == null) return string.Empty;
        s = s.ToUpperInvariant().Replace('J', 'I');
        var sb = new StringBuilder(s.Length);
        foreach (char c in s)
            if (ALPHABET.Contains(c))
                sb.Append(c);
        return sb.ToString();
    }

    private static string BuildKeyStream(string keyword)
    {
        keyword = NormalizeLatin(keyword);
        var used = new HashSet<char>();
        var sb = new StringBuilder();

        foreach (char c in keyword)
            if (used.Add(c))
                sb.Append(c);

        foreach (char c in ALPHABET)
            if (used.Add(c))
                sb.Append(c);

        return sb.ToString();
    }

    private (int row, int col) Find(char ch)
    {
        for (int i = 0; i < 5; i++)
            for (int j = 0; j < 5; j++)
                if (square[i, j] == ch)
                    return (i, j);
        throw new ArgumentException($"Символ {ch} вне квадрата");
    }

    private static List<(char a, char b)> ToDigraphs(string text, char filler = 'X')
    {
        var digraphs = new List<(char, char)>();
        text = NormalizeLatin(text);
        int i = 0;
        while (i < text.Length)
        {
            char a = text[i];
            char b;
            if (i + 1 < text.Length)
            {
                b = text[i + 1];
                if (a == b)
                {
                    b = filler;
                    i++;
                }
                else
                {
                    i += 2;
                }
            }
            else
            {
                b = filler;
                i++;
            }
            digraphs.Add((a, b));
        }
        return digraphs;
    }

    public string Encrypt(string plaintext)
    {
        var pairs = ToDigraphs(plaintext);
        var sb = new StringBuilder();
        foreach (var (a, b) in pairs)
        {
            var (r1, c1) = Find(a);
            var (r2, c2) = Find(b);
            if (r1 == r2)
            {
                sb.Append(square[r1, (c1 + 1) % 5]);
                sb.Append(square[r2, (c2 + 1) % 5]);
            }
            else if (c1 == c2)
            {
                sb.Append(square[(r1 + 1) % 5, c1]);
                sb.Append(square[(r2 + 1) % 5, c2]);
            }
            else
            {
                sb.Append(square[r1, c2]);
                sb.Append(square[r2, c1]);
            }
        }
        return sb.ToString();
    }

    public string Decrypt(string cipher)
    {
        var sb = new StringBuilder();
        for (int i = 0; i < cipher.Length; i += 2)
        {
            char a = cipher[i];
            char b = cipher[i + 1];
            var (r1, c1) = Find(a);
            var (r2, c2) = Find(b);
            if (r1 == r2)
            {
                sb.Append(square[r1, (c1 + 4) % 5]);
                sb.Append(square[r2, (c2 + 4) % 5]);
            }
            else if (c1 == c2)
            {
                sb.Append(square[(r1 + 4) % 5, c1]);
                sb.Append(square[(r2 + 4) % 5, c2]);
            }
            else
            {
                sb.Append(square[r1, c2]);
                sb.Append(square[r2, c1]);
            }
        }
        return sb.ToString();
    }

    public void PrintSquare()
    {
        for (int i = 0; i < 5; i++)
        {
            for (int j = 0; j < 5; j++)
                Console.Write($"{square[i, j],3}");
            Console.WriteLine();
        }
    }
}