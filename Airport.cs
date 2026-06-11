using System;
using System.Collections.Generic;
using System.Linq;

namespace AirportLab
{
    public class Airport
    {
        private string name;
        private string city;
        private string country;
        private List<Tariff> availableTariffs;
        private List<Ticket> soldTickets;
        private int terminalCount;
        private bool isInternational;

        public string Name
        {
            get { return name; }
            set { name = value; }
        }

        public string City
        {
            get { return city; }
            set { city = value; }
        }

        public string Country
        {
            get { return country; }
            set { country = value; }
        }

        public int TerminalCount
        {
            get { return terminalCount; }
            set { if (value > 0) terminalCount = value; }
        }

        public bool IsInternational
        {
            get { return isInternational; }
            set { isInternational = value; }
        }

        public List<Tariff> AvailableTariffs
        {
            get { return availableTariffs; }
            set { availableTariffs = value; }
        }

        public List<Ticket> SoldTickets
        {
            get { return soldTickets; }
            set { soldTickets = value; }
        }

        public Airport()
        {
            name = "Unknown";
            city = "Unknown";
            country = "Unknown";
            terminalCount = 1;
            isInternational = false;
            availableTariffs = new List<Tariff>();
            soldTickets = new List<Ticket>();
        }

        public Airport(string name, string city, string country, int terminalCount, bool isInternational)
        {
            this.name = name;
            this.city = city;
            this.country = country;
            this.terminalCount = terminalCount;
            this.isInternational = isInternational;
            availableTariffs = new List<Tariff>();
            soldTickets = new List<Ticket>();
        }

        public void AddTariff(Tariff tariff)
        {
            if (tariff == null)
                throw new ArgumentNullException(nameof(tariff));
            availableTariffs.Add(tariff);
        }

        public Ticket SellTicket(string destination, Passport passenger)
        {
            if (string.IsNullOrWhiteSpace(destination))
                throw new ArgumentException("Destination cannot be empty", nameof(destination));

            if (passenger == null)
                throw new ArgumentNullException(nameof(passenger));

            Tariff tariff = availableTariffs.Find(t => t.Destination.Equals(destination, StringComparison.OrdinalIgnoreCase));
            if (tariff == null)
                return null;

            Ticket ticket = new Ticket(tariff, passenger);
            soldTickets.Add(ticket);
            return ticket;
        }

        public decimal GetTotalForPassenger(string passportNumber)
        {
            if (string.IsNullOrWhiteSpace(passportNumber))
                return 0;

            return soldTickets
                .Where(t => t.Passenger.PassportNumber == passportNumber)
                .Sum(t => t.GetPrice());
        }

        public decimal GetTotalRevenue()
        {
            return soldTickets.Sum(t => t.GetPrice());
        }

        public int GetTotalTicketsSold()
        {
            return soldTickets.Count;
        }

        public List<Tariff> GetTariffs()
        {
            return availableTariffs.ToList();
        }

        public List<Ticket> GetSoldTickets()
        {
            return soldTickets.ToList();
        }

        public string GetAirportInfo()
        {
            return $"Аэропорт: {name}\nГород: {city}\nСтрана: {country}\nТерминалов: {terminalCount}\nМеждународный: {(isInternational ? "Да" : "Нет")}";
        }

        public bool HasTariffs()
        {
            return availableTariffs.Count > 0;
        }

        public bool HasSoldTickets()
        {
            return soldTickets.Count > 0;
        }

        public decimal GetAverageTicketPrice()
        {
            if (soldTickets.Count == 0) return 0;
            return soldTickets.Average(t => t.GetPrice());
        }

        public Dictionary<string, int> GetPopularDestinations()
        {
            return soldTickets
                .GroupBy(t => t.Tariff.Destination)
                .ToDictionary(g => g.Key, g => g.Count());
        }
    }
}