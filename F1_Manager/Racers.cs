using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;

namespace F1_Manager
{
    public class Racers
    {
        public class DriverInfo
        {
            public string Name { get; set; }
            public string Team { get; set; }
            public int Number { get; set; }
            public int Rating { get; set; }
            public string Check_Name { get; set; }
            public int points { get; set; }
            // KONŠTRUKTOR
            public DriverInfo(string name, string team, int number, int rating, int Points)
            {
                Name = name;
                Team = team;
                Number = number;
                Rating = rating;
                points = Points;
            }

        }

        public static class Drivers2025
        {
            public static List<DriverInfo> AllDrivers = new List<DriverInfo>()
        {
            new DriverInfo("Max Verstappen", "Red Bull", 1, 2000, 0),
            new DriverInfo("Liam Lawson", "Racing Bulls", 30, 1, 0),
            new DriverInfo("Charles Leclerc", "Ferrari", 16, 1, 0),
            new DriverInfo("Lewis Hamilton", "Ferrari", 44, 85, 0),
            new DriverInfo("Lando Norris", "McLaren", 4, 82, 0),
            new DriverInfo("Oscar Piastri", "McLaren", 81, 88, 0),
            new DriverInfo("George Russell", "Mercedes", 63, 85, 0),
            new DriverInfo("Kimi Antonelli", "Mercedes", 12, 85, 0),
            new DriverInfo("Fernando Alonso", "Aston Martin", 14, 90, 0),
            new DriverInfo("Lance Stroll", "Aston Martin", 18, 10, 0),
            new DriverInfo("Pierre Gasly", "Alpine", 10, 40, 0),
            new DriverInfo("Jack Doohan", "Alpine", 7, 20, 0),
            new DriverInfo("Esteban Ocon", "Haas", 31, 20, 0),
            new DriverInfo("Oliver Bearman", "Haas", 87, 35, 0),
            new DriverInfo("Alex Albon", "Williams", 23, 40, 0),
            new DriverInfo("Carlos Sainz", "Williams", 55, 60, 0),
            new DriverInfo("Yuki Tsunoda", "Red Bull", 22, 40, 0),
            new DriverInfo("Isack Hadjar", "Racing Bulls", 6, 69, 0),
            new DriverInfo("Nico Hulkenberg", "Kick Sauber", 27, 62, 0),
            new DriverInfo("Gabriel Bortoleto", "Kick Sauber", 5, 60, 0),
        };
            public static class Reserve
            {
                public static List<DriverInfo> AllReserveDrivers = new List<DriverInfo>()
                {
                    new DriverInfo("Roman Stanek", "Reserve", 67, 70, 0),
                    new DriverInfo("Jozef Král", "Reserve", 60, 89, 0)
                };
            }
        }

    }
}


