using System;
using System.Linq;

class Program
{
    static void Main()
    {
        Console.WriteLine("=== Частотный анализ ===\n");

        // 9. Запрос текста на кириллице
        Console.Write("Введите текст на кириллице: ");
        string input = Console.ReadLine();
        string normalized = Utils.NormalizeRussian(input, keepSpaces: true);
        Console.WriteLine("\nНормализованный текст:");
        Console.WriteLine(normalized);
        Pause();

        // 9.4 Частотный анализ исходного текста
        var countsOrig = FrequencyAnalyzer.CountRussianLetters(normalized);
        var sortedOrig = FrequencyAnalyzer.SortedByFreq(countsOrig);
        Console.WriteLine("\nЧастоты исходного текста:");
        Utils.PrintFrequencies(sortedOrig);
        Console.WriteLine("\nГистограмма (топ-15):");
        Utils.PrintHistogram(sortedOrig.Take(15).ToArray());
        Pause();

        // 9.5 Шифр Цезаря
        Console.Write("\nВведите ключ шифра Цезаря (целое число): ");
        int key = int.Parse(Console.ReadLine());
        var caesar = new CaesarCipher(key);
        string cleanedNoSpaces = Utils.NormalizeRussian(input, keepSpaces: false);
        string encCaesar = caesar.Encrypt(cleanedNoSpaces);
        Console.WriteLine($"\nЗашифровано (Цезарь, ключ={key}): {encCaesar}");
        Pause();

        // 9.6 Анализ зашифрованного текста
        var countsEnc = FrequencyAnalyzer.CountRussianLetters(encCaesar);
        var sortedEnc = FrequencyAnalyzer.SortedByFreq(countsEnc);
        Console.WriteLine("\nЧастоты зашифрованного текста:");
        Utils.PrintFrequencies(sortedEnc);
        Console.WriteLine("\nГистограмма (топ-15):");
        Utils.PrintHistogram(sortedEnc.Take(15).ToArray());
        Pause();

        // Перебор всех сдвигов
        Console.WriteLine("\nПеребор всех сдвигов:");
        for (int s = 0; s < Alphabet.RUS_N; s++)
        {
            var trial = new CaesarCipher(s);
            string dec = trial.Decrypt(encCaesar);
            Console.WriteLine($"s={s,2}: {dec}");
        }
        Pause();

        // Подбор по частоте
        int bestShift = FrequencyAnalyzer.CaesarShiftByFrequency(encCaesar);
        Console.WriteLine($"\nПодбор сдвига по частоте: предполагаемый сдвиг = {bestShift}");
        var guessed = new CaesarCipher(bestShift).Decrypt(encCaesar);
        Console.WriteLine($"Расшифровка: {guessed}");
        Pause();

        // 9.7 Шифр подстановки
        Console.WriteLine("\n=== Шифр подстановки ===");
        string perm = SubstitutionCipher.CreateRandomPermutation();
        Console.WriteLine("Случайная перестановка:");
        Console.WriteLine(perm);
        var sub = new SubstitutionCipher(perm);
        string encSub = sub.Encrypt(cleanedNoSpaces);
        Console.WriteLine($"\nЗашифровано (подстановка): {encSub}");
        Pause();

        var countsSub = FrequencyAnalyzer.CountRussianLetters(encSub);
        var sortedSub = FrequencyAnalyzer.SortedByFreq(countsSub);
        Console.WriteLine("\nЧастоты шифротекста (подстановка):");
        Utils.PrintFrequencies(sortedSub);
        Console.WriteLine("\nГистограмма (топ-15):");
        Utils.PrintHistogram(sortedSub.Take(15).ToArray());
        Pause();

        string guessSub = FrequencyAnalyzer.TrySimpleSubstitutionCrack(encSub);
        Console.WriteLine("\nПопытка расшифровки подстановки:");
        Console.WriteLine($"Результат: {guessSub}");
        Pause();

        // 9.8 Шифр Плейфера
        Console.WriteLine("\n=== Шифр Плейфера ===");
        Console.Write("Введите ключевое слово (латиница): ");
        string playfairKey = Console.ReadLine();
        var pf = new PlayfairCipher(playfairKey);
        Console.WriteLine("\nКвадрат Плейфера:");
        pf.PrintSquare();

        Console.Write("\nВведите текст для шифрования (латиница): ");
        string pfText = Console.ReadLine();
        string encPF = pf.Encrypt(pfText);
        Console.WriteLine($"\nЗашифровано (Плейфер): {encPF}");
        string decPF = pf.Decrypt(encPF);
        Console.WriteLine($"Расшифровано: {decPF}");

        Console.WriteLine("\n=== Работа завершена ===");
        Console.ReadKey();
    }

    static void Pause()
    {
        Console.WriteLine("\nНажмите любую клавишу для продолжения...");
        Console.ReadKey();
        Console.WriteLine();
    }
}