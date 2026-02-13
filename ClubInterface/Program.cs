using System;

namespace ClubInterface
{
    interface IClub
    {
        public int Id { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Fullname();
    }

    class ClubMember : IClub
    {
        public int Id { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }

        public string ClubName { get; set; }
        public string Role { get; set; }
        public int Years { get; set; }

        public ClubMember()
        {
            Id = 0;
            FirstName = string.Empty;
            LastName = string.Empty;
            ClubName = string.Empty;
            Role = string.Empty;
            Years = 0;
        }

        public ClubMember(int id, string firstName, string lastName, string clubName, string role, int years)
        {
            Id = id;
            FirstName = firstName;
            LastName = lastName;
            ClubName = clubName;
            Role = role;
            Years = years;
        }

        public string Fullname()
        {
            return FirstName + " " + LastName;
        }

        public string Display()
        {
            return $"Id: {Id}\nName: {Fullname()}\nClub: {ClubName}\nRole: {Role}\nYears: {Years}";
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            ClubMember member = new ClubMember(1, "Flash", "Gordon", "Running Club", "Captain", 3);
            Console.WriteLine(member.Display());
        }
    }
}
