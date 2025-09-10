using System;

class Kalkulator
{
    static void Main()
    {
        Console.WriteLine("Prosty kalkulator (+, -, *, /)");

        Console.Write("Podaj pierwszą liczbę: ");
        double liczba1 = Convert.ToDouble(Console.ReadLine());

        Console.Write("Podaj operator (+, -, *, /): ");
        char operacja = Convert.ToChar(Console.ReadLine());

        Console.Write("Podaj drugą liczbę: ");
        double liczba2 = Convert.ToDouble(Console.ReadLine());

        double wynik;

        switch (operacja)
        {
            case '+':
                wynik = liczba1 + liczba2;
                Console.WriteLine($"Wynik: {wynik}");
                break;

            case '-':
                wynik = liczba1 - liczba2;
                Console.WriteLine($"Wynik: {wynik}");
                break;

            case '*':
                wynik = liczba1 * liczba2;
                Console.WriteLine($"Wynik: {wynik}");
                break;

            case '/':
                if (liczba2 != 0)
                {
                    wynik = liczba1 / liczba2;
                    Console.WriteLine($"Wynik: {wynik}");
                }
                else
                {
                    Console.WriteLine("Błąd: Nie można dzielić przez zero!");
                }
                break;

            default:
                Console.WriteLine("Błąd: Nieznany operator.");
                break;
        }

        Console.WriteLine("Naciśnij dowolny klawisz, aby zakończyć...");
        Console.ReadKey();
    }
}
