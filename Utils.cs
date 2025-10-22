using System;
using System.Linq;
using System.Text;

public static class Utils
{
    public static string NormalizeRussian(string input, bool keepSpaces = false)
    {
        if (input == null) return string.Empty;
        var upper = input.ToUpperInvariant().Replace('Ё', 'Е');
        var sb = new StringBuilder(upper.Length);
        foreach (char c in upper)
        {
            if (c >= 'А' && c <= 'Я')
                sb.Append(c);
            else if (keepSpaces && c == ' ')
                sb.Append(' ');
        }
        return sb.ToString();
    }

    public static string NormalizeLatin(string input)
    {
        if (input == null) return string.Empty;
        var upper = input.ToUpperInvariant().Replace('J', 'I');
        var sb = new StringBuilder(upper.Length);
        foreach (char c in upper)
        {
            if (Alphabet.LAT.Contains(c))
                sb.Append(c);
        }
        return sb.ToString();
    }

    public static void PrintFrequencies((char letter, int count)[] stats)
    {
        int total = stats.Sum(t => t.count);
        if (total == 0)
        {
            Console.WriteLine("Нет букв для анализа.");
            return;
        }
        Console.WriteLine("Буква | Кол-во |   %");
        Console.WriteLine("----------------------");
        foreach (var s in stats)
        {
            double perc = s.count * 100.0 / total;
            Console.WriteLine($"{s.letter,3} | {s.count,6} | {perc,6:F2}%");
        }
    }

    public static void PrintHistogram((char letter, int count)[] stats, int maxWidth = 50)
    {
        int maxCount = stats.Length == 0 ? 0 : stats.Max(s => s.count);
        foreach (var p in stats)
        {
            int len = maxCount == 0 ? 0 : (int)Math.Round((double)p.count / maxCount * maxWidth);
            Console.Write($"{p.letter,2} | {p.count,6} | ");
            Console.WriteLine(new string('#', len));
        }
    }
}