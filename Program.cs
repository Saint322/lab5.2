using System;
using System.Collections.Generic;
using System.Linq;

namespace AirportLab
{
    class Program
    {
        static Airport airport = new Airport("Шереметьево", "Москва", "Россия", 6, true);

        static void Main(string[] args)
        {
            airport.AddTariff(new Tariff("Москва", FlightType.Domestic, 5000m));
            airport.AddTariff(new Tariff("Стамбул", FlightType.International, 12000m));
            airport.AddTariff(new Tariff("Анталья", FlightType.Charter, 8000m));
            airport.AddTariff(new Tariff("Сочи", FlightType.Domestic, 4500m));

            bool exit = false;
            while (!exit)
            {
                Console.Clear();
                Console.WriteLine("=== СИСТЕМА АЭРОПОРТА ===");
                Console.WriteLine(airport.GetAirportInfo());
                Console.WriteLine("\n1. Показать все тарифы");
                Console.WriteLine("2. Добавить новый тариф");
                Console.WriteLine("3. Купить билет");
                Console.WriteLine("4. Показать проданные билеты");
                Console.WriteLine("5. Показать сумму для пассажира");
                Console.WriteLine("6. Показать общую выручку");
                Console.WriteLine("7. Показать популярные направления");
                Console.WriteLine("8. Выход");
                Console.Write("\nВыберите действие: ");

                string choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        ShowTariffs();
                        break;
                    case "2":
                        AddNewTariff();
                        break;
                    case "3":
                        BuyTicket();
                        break;
                    case "4":
                        ShowSoldTickets();
                        break;
                    case "5":
                        ShowPassengerTotal();
                        break;
                    case "6":
                        ShowTotalRevenue();
                        break;
                    case "7":
                        ShowPopularDestinations();
                        break;
                    case "8":
                        exit = true;
                        break;
                    default:
                        Console.WriteLine("Неверный выбор!");
                        break;
                }

                if (!exit)
                {
                    Console.WriteLine("\nНажмите любую клавишу...");
                    Console.ReadKey();
                }
            }
        }

        static void ShowTariffs()
        {
            Console.WriteLine("\n=== Список тарифов ===");
            var tariffs = airport.GetTariffs();
            if (tariffs.Count == 0) 
            { 
                Console.WriteLine("Тарифы отсутствуют"); 
                return; 
            }
            for (int i = 0; i < tariffs.Count; i++)
                Console.WriteLine($"{i + 1}. {tariffs[i]}");
        }

        static void AddNewTariff()
        {
            Console.WriteLine("\n=== Добавление тарифа ===");
            Console.Write("Направление: "); 
            string dest = Console.ReadLine();
            if (string.IsNullOrWhiteSpace(dest)) 
            { 
                Console.WriteLine("Ошибка!"); 
                return; 
            }

            Console.WriteLine("Тип рейса: 1-Внутр, 2-Междунар, 3-Чартер");
            string typeChoice = Console.ReadLine();
            FlightType type;
            
            if (typeChoice == "1")
                type = FlightType.Domestic;
            else if (typeChoice == "2")
                type = FlightType.International;
            else if (typeChoice == "3")
                type = FlightType.Charter;
            else
            {
                Console.WriteLine("Ошибка!");
                return;
            }

            Console.Write("Цена: ");
            if (!decimal.TryParse(Console.ReadLine(), out decimal price) || price <= 0)
            {
                Console.WriteLine("Ошибка!"); 
                return;
            }

            airport.AddTariff(new Tariff(dest, type, price));
            Console.WriteLine("Тариф добавлен!");
        }

        static void BuyTicket()
        {
            Console.WriteLine("\n=== Покупка билета ===");
            var tariffs = airport.GetTariffs();
            if (!airport.HasTariffs()) 
            { 
                Console.WriteLine("Нет тарифов!"); 
                return; 
            }

            for (int i = 0; i < tariffs.Count; i++)
                Console.WriteLine($"{i + 1}. {tariffs[i].Destination} - {tariffs[i].Price:C}");

            Console.Write("Выберите направление: ");
            if (!int.TryParse(Console.ReadLine(), out int idx) || idx < 1 || idx > tariffs.Count)
            {
                Console.WriteLine("Ошибка!"); 
                return;
            }

            Console.Write("Имя: "); 
            string fn = Console.ReadLine();
            Console.Write("Фамилия: "); 
            string ln = Console.ReadLine();
            Console.Write("Номер паспорта: "); 
            string passportNum = Console.ReadLine();

            if (string.IsNullOrWhiteSpace(fn) || string.IsNullOrWhiteSpace(ln) || string.IsNullOrWhiteSpace(passportNum))
            {
                Console.WriteLine("Ошибка!"); 
                return;
            }

            Ticket ticket = airport.SellTicket(tariffs[idx - 1].Destination, new Passport(fn, ln, passportNum));
            if (ticket != null) 
                Console.WriteLine($"Билет продан! Цена: {ticket.GetPrice():C}");
            else 
                Console.WriteLine("Ошибка!");
        }

        static void ShowSoldTickets()
        {
            Console.WriteLine("\n=== Проданные билеты ===");
            var tickets = airport.GetSoldTickets();
            if (!airport.HasSoldTickets()) 
            { 
                Console.WriteLine("Нет продаж"); 
                return; 
            }
            foreach (var t in tickets) 
                Console.WriteLine(t);
            Console.WriteLine($"\nВсего продано: {airport.GetTotalTicketsSold()}");
        }

        static void ShowPassengerTotal()
        {
            Console.WriteLine("\n=== Сумма по пассажиру ===");
            var tickets = airport.GetSoldTickets();
            if (!airport.HasSoldTickets()) 
            { 
                Console.WriteLine("Нет продаж"); 
                return; 
            }

            var passengers = tickets.Select(t => t.Passenger).GroupBy(p => p.PassportNumber).Select(g => g.First()).ToList();
            for (int i = 0; i < passengers.Count; i++)
                Console.WriteLine($"{i + 1}. {passengers[i]}");

            Console.Write("Выберите пассажира: ");
            if (!int.TryParse(Console.ReadLine(), out int idx) || idx < 1 || idx > passengers.Count)
            {
                Console.WriteLine("Ошибка!"); 
                return;
            }

            decimal total = airport.GetTotalForPassenger(passengers[idx - 1].PassportNumber);
            Console.WriteLine($"Общая сумма: {total:C}");
        }

        static void ShowTotalRevenue()
        {
            Console.WriteLine($"\nОбщая выручка: {airport.GetTotalRevenue():C}");
            Console.WriteLine($"Средняя цена билета: {airport.GetAverageTicketPrice():C}");
        }

        static void ShowPopularDestinations()
        {
            Console.WriteLine("\n=== Популярные направления ===");
            var destinations = airport.GetPopularDestinations();
            if (destinations.Count == 0)
            {
                Console.WriteLine("Нет проданных билетов");
                return;
            }
            foreach (var dest in destinations)
                Console.WriteLine($"{dest.Key}: {dest.Value} билетов");
        }
    }
}