class Program
{
    // 1) Процент посещений: сколько '+' среди отметок '+' и 'н', целое число, дробная часть отбрасывается.
    //    Отметки 'у' (уважительная причина) не считаются совсем. Если '+' и 'н' нет — 100.
    // Пример: "++у+н" → 3 из 4 → 75
    static int Percent(string marks)
    {
        int present = 0; // сколько '+'
        int absent = 0;  // сколько 'н'
        foreach (char mark in marks)
        {
            if (mark == '+') present++;
            if (mark == 'н') absent++;
        }

        int total = present + absent; // 'у' сюда не входит
        if (total == 0)
            return 100;
        return present * 100 / total; // деление целых чисел само отбрасывает дробь
    }

    // 2) Самая длинная серия пропусков: сколько 'н' подряд. Любая другая отметка серию прерывает.
    // Пример: "+нн+ннн+" → 3
    static int LongestAbsence(string marks)
    {
        int current = 0; // текущая серия пропусков
        int longest = 0; // самая длинная серия
        foreach (char mark in marks)
        {
            if (mark == 'н')
            {
                current++;
                if (current > longest)
                    longest = current;
            }
            else
            {
                current = 0; // любая другая отметка прерывает серию
            }
        }
        return longest;
    }

    // 3) Имена студентов, у которых Percent меньше minPercent, в новом массиве, в порядке списка.
    //    Размер массива сначала посчитайте (как в Задании 8 про высокий балл на РО 4.2).
    static string[] AtRisk(Attendance[] list, int minPercent)
    {
        // Первый проход: считаем, сколько таких студентов
        int count = 0;
        foreach (Attendance a in list)
        {
            if (Percent(a.Marks) < minPercent)
                count++;
        }

        // Второй проход: записываем их имена в массив нужного размера
        string[] names = new string[count];
        int index = 0;
        foreach (Attendance a in list)
        {
            if (Percent(a.Marks) < minPercent)
            {
                names[index] = a.Name;
                index++;
            }
        }
        return names;
    }

    static void Main()
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;

        Check("Percent(\"++++\")", Percent("++++"), 100);
        Check("Percent(\"+н+н\")", Percent("+н+н"), 50);
        Check("Percent(\"++у+н\")", Percent("++у+н"), 75);
        Check("Percent(\"+++нн+\")", Percent("+++нн+"), 66);
        Check("Percent(\"ууу\")", Percent("ууу"), 100);
        Check("Percent(\"\")", Percent(""), 100);

        Check("LongestAbsence(\"+нн+ннн+\")", LongestAbsence("+нн+ннн+"), 3);
        Check("LongestAbsence(\"++++\")", LongestAbsence("++++"), 0);
        Check("LongestAbsence(\"нннн\")", LongestAbsence("нннн"), 4);
        Check("LongestAbsence(\"ннуннн\")", LongestAbsence("ннуннн"), 3);
        Check("LongestAbsence(\"\")", LongestAbsence(""), 0);

        Attendance[] small =
        {
            new Attendance("А", "+н"),
            new Attendance("Б", "++"),
            new Attendance("В", "нн+"),
        };
        Check("AtRisk(А 50%, Б 100%, В 33%; меньше 60)", string.Join(", ", AtRisk(small, 60)), "А, В");
        Check("AtRisk(группа, меньше 50)", string.Join(", ", AtRisk(OurGroup.Journal, 50)), "");
        Check("AtRisk(группа, меньше 75)", string.Join(", ", AtRisk(OurGroup.Journal, 75)),
            "Сәрсенбаев Ерлан Қайратұлы, Щербаков Фёдор Павлович, Әлиев Мұрат Серікұлы, Тоқтарова Гүлназ Ғаниқызы");

        Console.WriteLine();
        Console.WriteLine($"Посещаемость группы {OurGroup.Name}:");
        foreach (Attendance a in OurGroup.Journal)
            Console.WriteLine($"{a.Name}: {Percent(a.Marks)}%, самая длинная серия пропусков {LongestAbsence(a.Marks)}");
        Console.WriteLine($"Под угрозой (меньше 75%): {AtRisk(OurGroup.Journal, 75).Length} чел.");
    }

    static void Check(string what, int result, int expected)
    {
        string status = result == expected ? "OK" : "ОШИБКА";
        Console.WriteLine($"{what}: получено {result}, ожидалось {expected} - {status}");
    }

    static void Check(string what, string result, string expected)
    {
        string status = result == expected ? "OK" : "ОШИБКА";
        Console.WriteLine($"{what}: получено \"{result}\", ожидалось \"{expected}\" - {status}");
    }
}
