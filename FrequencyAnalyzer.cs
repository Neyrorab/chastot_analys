using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
public static class FrequencyAnalyzer
{
    public static Dictionary<char, int> CountRussianLetters(string text)
    {
        var dict = new Dictionary<char, int>();
        for (char c = 'А'; c <= 'Я'; c++)
            dict[c] = 0;

        if (string.IsNullOrEmpty(text)) return dict;

        foreach (char c in text)
        {
            if (c >= 'А' && c <= 'Я')
                dict[c]++;
        }
        return dict;
    }

    public static (char, int)[] SortedByFreq(Dictionary<char, int> counts)
    {
        return counts
            .OrderByDescending(kv => kv.Value)
            .Select(kv => (kv.Key, kv.Value))
            .ToArray();
    }

    public static double[] FrequencyVector(Dictionary<char, int> counts)
    {
        var vec = new double[counts.Count];
        int total = counts.Values.Sum();
        int i = 0;
        foreach (var kv in counts.OrderBy(kv => kv.Key))
        {
            vec[i++] = total == 0 ? 0.0 : kv.Value * 100.0 / total;
        }
        return vec;
    }

    public static double[] RussianAlphabetOrder()
    {
        var map = new Dictionary<char, double>
        {
            {'А',7.35},{'Б',1.59},{'В',4.54},{'Г',1.70},{'Д',2.98},
            {'Е',8.45},{'Ж',0.94},{'З',1.65},{'И',7.26},{'К',3.49},
            {'Л',4.40},{'М',3.21},{'Н',6.70},{'О',8.01},{'П',2.81},
            {'Р',4.73},{'С',5.47},{'Т',6.26},{'У',2.62},{'Ф',0.26},
            {'Х',0.97},{'Ц',0.32},{'Ч',1.44},{'Ш',0.73},{'Щ',0.36},
            {'Ъ',0.04},{'Ы',1.90},{'Ь',1.74},{'Э',0.32},{'Ю',0.36},{'Я',2.01}
        };
        var result = new double[Alphabet.RUS_N];
        int idx = 0;
        for (char c = 'А'; c <= 'Я'; c++)
            result[idx++] = map.ContainsKey(c) ? map[c] : 0.0;
        return result;
    }

    public static int CaesarShiftByFrequency(string cipher)
    {
        var counts = CountRussianLetters(cipher);
        var vec = FrequencyVector(counts);
        var refVec = RussianAlphabetOrder();
        int N = vec.Length;
        double bestScore = double.NegativeInfinity;
        int bestShift = 0;

        for (int shift = 0; shift < N; shift++)
        {
            double score = 0.0;
            for (int i = 0; i < N; i++)
            {
                int j = (i + shift) % N;
                score += vec[j] * refVec[i];
            }
            if (score > bestScore)
            {
                bestScore = score;
                bestShift = shift;
            }
        }
        return bestShift;
    }

    public static string TrySimpleSubstitutionCrack(string cipher)
    {
        var counts = CountRussianLetters(cipher);
        var sortedCipher = counts
            .Where(kv => kv.Value > 0)
            .OrderByDescending(kv => kv.Value)
            .Select(kv => kv.Key)
            .ToArray();

        char[] refOrder = "ЕОАИНТСРВЛКМДПУЯЫЬГЗБЧЙХЖШЮЦЩЭФЁ".ToCharArray();
        var map = new Dictionary<char, char>();
        int lim = Math.Min(sortedCipher.Length, refOrder.Length);
        for (int i = 0; i < lim; i++)
        {
            map[sortedCipher[i]] = refOrder[i];
        }

        var sb = new StringBuilder();
        foreach (char c in cipher)
        {
            sb.Append(map.ContainsKey(c) ? map[c] : '?');
        }
        return sb.ToString();
    }
}