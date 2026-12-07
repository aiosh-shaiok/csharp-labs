
using System;

struct AEROFLOT
{
    public string Destination;
    public int FlightNumber;
    public string AircraftType;
}

class Program
{
    static void Main()
    {
        AEROFLOT[] flights = new AEROFLOT[5];

        for (int i = 0; i < flights.Length; i++)
        {
            Console.WriteLine($"\n{i + 1}-рейс");

            Console.Write("Баратын қала: ");
            flights[i].Destination = Console.ReadLine() ?? "";

            Console.Write("Рейс нөмірі: ");
            int number;

            while (!int.TryParse(Console.ReadLine(), out number))
            {
                Console.Write("Сан енгізіңіз: ");
            }

            flights[i].FlightNumber = number;

            Console.Write("Ұшақ типі: ");
            flights[i].AircraftType = Console.ReadLine() ?? "";
        }

        Console.WriteLine("\nРейстер кестесі:");
        Console.WriteLine(new string('-', 55));
        Console.WriteLine("{0,-20}{1,-15}{2,-20}",
            "Баратын қала", "Рейс нөмірі", "Ұшақ типі");
        Console.WriteLine(new string('-', 55));

        for (int i = 0; i < flights.Length; i++)
        {
            Console.WriteLine("{0,-20}{1,-15}{2,-20}",
                flights[i].Destination,
                flights[i].FlightNumber,
                flights[i].AircraftType);
        }

        Console.WriteLine(new string('-', 55));
   for (int i = 0; i < flights.Length - 1; i++)
{
    for (int j = 0; j < flights.Length - i - 1; j++)
    {
        if (flights[j].FlightNumber > flights[j + 1].FlightNumber)
        {
            AEROFLOT temp = flights[j];
            flights[j] = flights[j + 1];
            flights[j + 1] = temp;
        }
    }
}

Console.WriteLine("\nСұрыпталған рейстер:");
Console.WriteLine(new string('-', 55));

Console.WriteLine("{0,-20}{1,-15}{2,-20}",
    "Баратын қала", "Рейс нөмірі", "Ұшақ типі");

Console.WriteLine(new string('-', 55));

for (int i = 0; i < flights.Length; i++)
{
    Console.WriteLine("{0,-20}{1,-15}{2,-20}",
        flights[i].Destination,
        flights[i].FlightNumber,
        flights[i].AircraftType);
}
for (int i = 0; i < flights.Length - 1; i++)
{
    for (int j = 0; j < flights.Length - i - 1; j++)
    {
        if (flights[j].FlightNumber > flights[j + 1].FlightNumber)
        {
            AEROFLOT temp = flights[j];
            flights[j] = flights[j + 1];
            flights[j + 1] = temp;
        }
    }
}

Console.WriteLine("\nСұрыпталған рейстер:");
Console.WriteLine(new string('-', 55));

Console.WriteLine("{0,-20}{1,-15}{2,-20}",
    "Баратын қала", "Рейс нөмірі", "Ұшақ типі");

Console.WriteLine(new string('-', 55));

for (int i = 0; i < flights.Length; i++)
{
    Console.WriteLine("{0,-20}{1,-15}{2,-20}",
        flights[i].Destination,
        flights[i].FlightNumber,
        flights[i].AircraftType);
}

for (int i = 0; i < flights.Length - 1; i++)
{
    for (int j = 0; j < flights.Length - i - 1; j++)
    {
        if (flights[j].FlightNumber > flights[j + 1].FlightNumber)
        {
            AEROFLOT temp = flights[j];
            flights[j] = flights[j + 1];
            flights[j + 1] = temp;
        }
    }
}

Console.WriteLine("\nСұрыпталған рейстер:");
Console.WriteLine(new string('-', 55));

Console.WriteLine("{0,-20}{1,-15}{2,-20}",
    "Баратын қала", "Рейс нөмірі", "Ұшақ типі");

Console.WriteLine(new string('-', 55));

for (int i = 0; i < flights.Length; i++)
{
    Console.WriteLine("{0,-20}{1,-15}{2,-20}",
        flights[i].Destination,
        flights[i].FlightNumber,
        flights[i].AircraftType);
}

Console.WriteLine(new string('-', 55));
    }
}
