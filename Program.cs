using System;
using System.Collections.Generic;
using System.Text;

// ---------- Класс дроби ----------
class Fraction
{
    private int numerator;    // числитель
    private int denominator;  // знаменатель

    public Fraction(int numerator, int denominator)
    {
        if (denominator == 0)
            throw new ArgumentException("Знаменатель не может быть равен нулю!");

        this.numerator = numerator;
        this.denominator = denominator;

        Simplify();
    }

    // Наибольший общий делитель (алгоритм Евклида)
    private int GCD(int a, int b)
    {
        a = Math.Abs(a);
        b = Math.Abs(b);

        while (b != 0)
        {
            int temp = b;
            b = a % b;
            a = temp;
        }

        return a;
    }

    // Сокращение дроби; знак всегда хранится в числителе
    public void Simplify()
    {
        int gcd = GCD(numerator, denominator);

        if (gcd != 0)
        {
            numerator /= gcd;
            denominator /= gcd;
        }

        if (denominator < 0)
        {
            numerator = -numerator;
            denominator = -denominator;
        }
    }

    // checked(...) вызывает OverflowException, если число не помещается в int
    public Fraction Add(Fraction other)
    {
        return new Fraction(
            checked(numerator * other.denominator + other.numerator * denominator),
            checked(denominator * other.denominator));
    }

    public Fraction Subtract(Fraction other)
    {
        return new Fraction(
            checked(numerator * other.denominator - other.numerator * denominator),
            checked(denominator * other.denominator));
    }

    public Fraction Multiply(Fraction other)
    {
        return new Fraction(
            checked(numerator * other.numerator),
            checked(denominator * other.denominator));
    }

    public Fraction Divide(Fraction other)
    {
        if (other.numerator == 0)
            throw new DivideByZeroException("Делить на ноль нельзя!");

        return new Fraction(
            checked(numerator * other.denominator),
            checked(denominator * other.numerator));
    }

    // Возвращает 1, если эта дробь больше, -1, если меньше, 0, если равны
    public int Compare(Fraction other)
    {
        long left = (long)numerator * other.denominator;
        long right = (long)other.numerator * denominator;

        return left.CompareTo(right);
    }

    // Обратная дробь: 2/3 -> 3/2
    public Fraction Reciprocal()
    {
        if (numerator == 0)
            throw new DivideByZeroException("Для нуля обратной дроби не существует!");

        return new Fraction(denominator, numerator);
    }

    // Возведение в целую степень (в том числе отрицательную)
    public Fraction Power(int exponent)
    {
        Fraction result = new Fraction(1, 1);

        for (int i = 0; i < Math.Abs(exponent); i++)
            result = result.Multiply(this);

        if (exponent < 0)
            result = result.Reciprocal();

        return result;
    }

    // Правильная дробь: числитель по модулю меньше знаменателя
    public bool IsProper()
    {
        return Math.Abs(numerator) < denominator;
    }

    public double ToDecimal()
    {
        return (double)numerator / denominator;
    }

    public string ToMixedNumber()
    {
        int whole = numerator / denominator;
        int remainder = Math.Abs(numerator % denominator);

        if (remainder == 0)
            return whole.ToString();

        if (whole == 0)
            return $"{numerator}/{denominator}";

        return $"{whole} {remainder}/{denominator}";
    }

    public override string ToString()
    {
        return $"{numerator}/{denominator}";
    }

    // ----- Перегрузка операторов -----
    public static Fraction operator +(Fraction a, Fraction b) { return a.Add(b); }
    public static Fraction operator -(Fraction a, Fraction b) { return a.Subtract(b); }
    public static Fraction operator *(Fraction a, Fraction b) { return a.Multiply(b); }
    public static Fraction operator /(Fraction a, Fraction b) { return a.Divide(b); }

    // Дроби всегда хранятся сокращёнными, поэтому равные дроби имеют одинаковые поля
    public static bool operator ==(Fraction a, Fraction b)
    {
        if (ReferenceEquals(a, b)) return true;
        if (ReferenceEquals(a, null) || ReferenceEquals(b, null)) return false;
        return a.numerator == b.numerator && a.denominator == b.denominator;
    }

    public static bool operator !=(Fraction a, Fraction b)
    {
        return !(a == b);
    }

    public override bool Equals(object obj)
    {
        Fraction other = obj as Fraction;
        return !ReferenceEquals(other, null) && this == other;
    }

    public override int GetHashCode()
    {
        return numerator * 31 + denominator;
    }
}

// ---------- Программа ----------
class Program
{
    const int Limit = 10000;  // ограничение на вводимые числа, чтобы не было переполнения

    static void Main()
    {
        Console.OutputEncoding = Encoding.UTF8;
        Console.InputEncoding = Encoding.UTF8;

        List<string> history = new List<string>();
        bool again = true;

        while (again)
        {
            Console.WriteLine("================================");
            Console.WriteLine("       КАЛЬКУЛЯТОР ДРОБЕЙ");
            Console.WriteLine("================================");

            string text1, text2;
            Fraction f1 = ReadFraction("Введите первую дробь:", out text1);
            Fraction f2 = ReadFraction("Введите вторую дробь:", out text2);

            ShowMenu();
            int choice = ReadInt("Ваш выбор: ", 1, 10);

            try
            {
                string line = Calculate(choice, f1, f2, text1);
                history.Add(line);
            }
            catch (DivideByZeroException ex)
            {
                Console.WriteLine("Ошибка: " + ex.Message);
            }
            catch (OverflowException)
            {
                Console.WriteLine("Ошибка: числа получились слишком большими.");
            }

            again = AskContinue(history);
        }

        if (history.Count > 0)
            ShowHistory(history);

        Console.WriteLine("До свидания!");
    }

    static void ShowMenu()
    {
        Console.WriteLine();
        Console.WriteLine("Выберите операцию:");
        Console.WriteLine("1. Сложение");
        Console.WriteLine("2. Вычитание");
        Console.WriteLine("3. Умножение");
        Console.WriteLine("4. Деление");
        Console.WriteLine("5. Сравнение");
        Console.WriteLine("6. Сокращение (первая дробь)");
        Console.WriteLine("7. Возведение в степень (первая дробь)");
        Console.WriteLine("8. Обратная дробь (первая дробь)");
        Console.WriteLine("9. Правильная или неправильная (первая дробь)");
        Console.WriteLine("10. Смешанное число (первая дробь)");
        Console.WriteLine();
    }

    // Выполняет выбранную операцию, печатает результат и возвращает строку для истории
    static string Calculate(int choice, Fraction f1, Fraction f2, string text1)
    {
        string line;
        Fraction result = null;

        switch (choice)
        {
            case 1:
                result = f1 + f2;
                line = f1 + " + " + f2 + " = " + result;
                break;
            case 2:
                result = f1 - f2;
                line = f1 + " - " + f2 + " = " + result;
                break;
            case 3:
                result = f1 * f2;
                line = f1 + " * " + f2 + " = " + result;
                break;
            case 4:
                result = f1 / f2;
                line = f1 + " / " + f2 + " = " + result;
                break;
            case 5:
                int c = f1.Compare(f2);
                string sign = c > 0 ? ">" : (c < 0 ? "<" : "=");
                line = f1 + " " + sign + " " + f2;
                break;
            case 6:
                f1.Simplify();
                result = f1;
                line = text1 + " = " + f1;
                break;
            case 7:
                int exponent = ReadInt("Степень (от -10 до 10): ", -10, 10);
                result = f1.Power(exponent);
                line = "(" + f1 + ")^" + exponent + " = " + result;
                break;
            case 8:
                result = f1.Reciprocal();
                line = "Обратная дробь для " + f1 + " = " + result;
                break;
            case 9:
                string kind = f1.IsProper() ? "правильная" : "неправильная";
                line = f1 + " - " + kind + " дробь";
                break;
            default:
                line = f1 + " = " + f1.ToMixedNumber();
                break;
        }

        Console.WriteLine();
        Console.WriteLine("Результат: " + line);
        if (result != null)
            Console.WriteLine("В десятичном виде: " + result.ToDecimal().ToString("0.####"));

        return line;
    }

    static Fraction ReadFraction(string title, out string original)
    {
        Console.WriteLine();
        Console.WriteLine(title);

        int n = ReadInt("Числитель: ", -Limit, Limit);
        int d;
        do
        {
            d = ReadInt("Знаменатель: ", -Limit, Limit);
            if (d == 0)
                Console.WriteLine("Знаменатель не может быть равен нулю!");
        } while (d == 0);

        original = n + "/" + d;  // как ввёл пользователь, до сокращения
        return new Fraction(n, d);
    }

    // Просит ввести целое число, пока оно не будет корректным
    static int ReadInt(string prompt, int min, int max)
    {
        while (true)
        {
            Console.Write(prompt);
            string text = Console.ReadLine();

            if (text == null)  // ввод закончился
                Environment.Exit(0);

            int value;
            if (int.TryParse(text.Trim(), out value) && value >= min && value <= max)
                return value;

            Console.WriteLine("Введите целое число от " + min + " до " + max + ".");
        }
    }

    static bool AskContinue(List<string> history)
    {
        while (true)
        {
            Console.Write("\nПродолжить работу? (да / нет / история): ");
            string answer = Console.ReadLine();

            if (answer == null)
                return false;

            answer = answer.Trim().ToLower();

            if (answer == "да" || answer == "д" || answer == "yes" || answer == "y")
                return true;
            if (answer == "нет" || answer == "н" || answer == "no" || answer == "n")
                return false;
            if (answer == "история")
                ShowHistory(history);
            else
                Console.WriteLine("Введите «да», «нет» или «история».");
        }
    }

    static void ShowHistory(List<string> history)
    {
        Console.WriteLine();
        Console.WriteLine("История вычислений:");

        if (history.Count == 0)
        {
            Console.WriteLine("  пока пусто");
            return;
        }

        for (int i = 0; i < history.Count; i++)
            Console.WriteLine("  " + (i + 1) + ". " + history[i]);
    }
}