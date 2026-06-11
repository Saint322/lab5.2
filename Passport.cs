namespace AirportLab
{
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
}