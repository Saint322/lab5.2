using System;
using System.Collections.Generic;
using System.Linq;

namespace AirportLab
{
    // Перечисление для типов рейсов
    public enum FlightType
    {
        Domestic,
        International,
        Charter
    }

    // Класс "Тариф"
    public class Tariff
    {
        public string Destination { get; set; }
        public FlightType Type { get; set; }
        public decimal Price { get; set; }

        public Tariff(string destination, FlightType type, decimal price)
        {
            Destination = destination;
            Type = type;
            Price = price;
        }

        public override string ToString()
        {
            return $"{Destination} ({Type}) - {Price:C}";
        }
    }

    // Класс "Паспортные данные"
    public class Passport
    {
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string PassportNumber { get; set; }

        public Passport(string firstName, string lastName, string passportNumber)
        {
            FirstName = firstName;
            LastName = lastName;
            PassportNumber = passportNumber;
        }

        public override string ToString()
        {
            return $"{FirstName} {LastName} ({PassportNumber})";
        }
    }

    // Класс "Билет"
    public class Ticket
    {
        public Tariff Tariff { get; set; }
        public Passport Passenger { get; set; }
        public DateTime PurchaseDate { get; set; }

        public Ticket(Tariff tariff, Passport passenger)
        {
            Tariff = tariff;
            Passenger = passenger;
            PurchaseDate = DateTime.Now;
        }

        public decimal GetPrice()
        {
            return Tariff.Price;
        }

        public override string ToString()
        {
            return $"Билет: {Tariff.Destination} | {Passenger} | {Tariff.Price:C} | {PurchaseDate}";
        }
    }

    // Класс "Касса аэропорта"
    public class TicketOffice
    {
        private List<Tariff> tariffs = new List<Tariff>();
        private List<Ticket> soldTickets = new List<Ticket>();

        // Добавление тарифа
        public void AddTariff(Tariff tariff)
        {
            tariffs.Add(tariff);
            Console.WriteLine($"Добавлен тариф: {tariff}");
        }

        // Регистрация покупки билета
        public Ticket SellTicket(string destination, Passport passenger)
        {
            Tariff tariff = tariffs.Find(t => t.Destination.Equals(destination, StringComparison.OrdinalIgnoreCase));
            if (tariff == null)
            {
                Console.WriteLine($"Ошибка: направление '{destination}' не найдено.");
                return null;
            }

            Ticket ticket = new Ticket(tariff, passenger);
            soldTickets.Add(ticket);
            Console.WriteLine($"Продан билет: {ticket}");
            return ticket;
        }

        // Расчет стоимости билетов, купленных конкретным пассажиром
        public decimal GetTotalForPassenger(string passportNumber)
        {
            return soldTickets
                .Where(t => t.Passenger.PassportNumber == passportNumber)
                .Sum(t => t.GetPrice());
        }

        // Расчет стоимости всех проданных билетов
        public decimal GetTotalSold()
        {
            return soldTickets.Sum(t => t.GetPrice());
        }

        // Вывод всех тарифов
        public void PrintTariffs()
        {
            Console.WriteLine("\nСписок тарифов:");
            foreach (var t in tariffs)
                Console.WriteLine(t);
        }

        // Вывод всех проданных билетов
        public void PrintSoldTickets()
        {
            Console.WriteLine("\nПроданные билеты:");
            foreach (var t in soldTickets)
                Console.WriteLine(t);
        }
    }

    // Основной класс для демонстрации
    class Program
    {
        static void Main(string[] args)
        {
            // Создаем кассу
            TicketOffice office = new TicketOffice();

            // Ввод тарифов
            office.AddTariff(new Tariff("Москва", FlightType.Domestic, 5000m));
            office.AddTariff(new Tariff("Стамбул", FlightType.International, 12000m));
            office.AddTariff(new Tariff("Анталья", FlightType.Charter, 8000m));
            office.AddTariff(new Tariff("Сочи", FlightType.Domestic, 4500m));

            // Ввод паспортных данных пассажиров
            Passport p1 = new Passport("Иван", "Иванов", "1234 567890");
            Passport p2 = new Passport("Мария", "Петрова", "0987 654321");

            // Регистрация покупок билетов
            office.SellTicket("Стамбул", p1);
            office.SellTicket("Москва", p1);
            office.SellTicket("Сочи", p2);
            office.SellTicket("Анталья", p2);
            office.SellTicket("Москва", p2);

            // Печать состояния
            office.PrintTariffs();
            office.PrintSoldTickets();

            // Расчеты
            Console.WriteLine($"\nСумма билетов Иванова: {office.GetTotalForPassenger("1234 567890"):C}");
            Console.WriteLine($"Сумма билетов Петровой: {office.GetTotalForPassenger("0987 654321"):C}");
            Console.WriteLine($"Общая выручка: {office.GetTotalSold():C}");
        }
    }
}