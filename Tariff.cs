using System;

namespace AirportLab
{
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
}