using System;

namespace AirportLab
{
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
}