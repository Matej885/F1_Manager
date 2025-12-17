using System;
using System.Threading;

namespace F1_Manager
{
    public class Game_Scenes
    {
        public void Startup()
        {
            Console.WriteLine("Welcome to F1 Manager!");
            Thread.Sleep(1500);

            Console.WriteLine("Loading game...");
            int total = 22;
            for (int i = 0; i < total; i++)
            {
                Console.Write("#");
                Thread.Sleep(50);
            }

            Console.WriteLine("\nGame is loaded!");
        }

        public static void SetUp(PlayerTeam player, Tracks tracks)
        {
            List<string> racestogo = new List<string>();
            Console.Write("Enter your team name: ");
            player.teamName = Console.ReadLine();

            bool teamExists = true;

            while (teamExists)
            {
                teamExists = false;

                foreach (var driver in Racers.Drivers2025.AllDrivers)
                {
                    if (driver.Team.ToLower() == player.teamName.ToLower())
                    {
                        teamExists = true;
                        Console.Write("This team is in real F1! Make other name: ");
                        player.teamName = Console.ReadLine();
                        break;
                    }
                }
            }
            Console.Clear();
            Console.Write("Enter your name: ");
            player.playername = Console.ReadLine();

            Console.WriteLine($"Welcome {player.playername}, you are managing team: {player.teamName}");
            Thread.Sleep(2000);
            Console.Clear();
            Console.WriteLine("Pick your first driver:");
            int count = 1;
            foreach (var driver in Racers.Drivers2025.AllDrivers)
            {
                Console.WriteLine($"{count}: {driver.Name} - ({driver.Team}) Rating: {driver.Rating}, Racing Number: {driver.Number}");
                count++;
            }
            int pick1 = int.Parse(Console.ReadLine());
            player.driver1rating = Racers.Drivers2025.AllDrivers[pick1 - 1].Rating;
            player.driver1name = Racers.Drivers2025.AllDrivers[pick1 - 1].Name;
            Racers.Drivers2025.AllDrivers.RemoveAt(pick1 - 1);

            Console.WriteLine($"Your first driver: {player.driver1name}");
            Thread.Sleep(2000);
            Console.Clear();

            Console.WriteLine("Pick your second driver:");

            int count2 = 1;
            foreach (var driver in Racers.Drivers2025.AllDrivers)
            {
                Console.WriteLine($"{count2}: {driver.Name} - ({driver.Team}) Rating: {driver.Rating}, Racing Number: {driver.Number}");
                count2++;
            }

            int pick2 = int.Parse(Console.ReadLine());
            player.driver2rating = Racers.Drivers2025.AllDrivers[pick2 - 1].Rating;
            player.driver2name = Racers.Drivers2025.AllDrivers[pick2 - 1].Name;
            Racers.Drivers2025.AllDrivers.RemoveAt(pick2 - 1);
            Console.Clear();
            Console.WriteLine($"Your second driver: {player.driver2name}");
            Thread.Sleep(2000);
            Console.Clear();
            Console.WriteLine("How many races do u want to do? ");
            string races = Console.ReadLine();
            int racesint = int.Parse(races);
            Random random = new Random();
            while (racestogo.Count < racesint)
            {
                if (racestogo.Count < racesint)
                {
                    int index = random.Next(tracks.Track.Count);
                    racestogo.Add(tracks.Track[index]);
                    tracks.Track.RemoveAt(index);
                }
                else
                {
                    break;            
                }
            }
            Console.Write("The tracks you will be racing are:");
            foreach (var track in racestogo)
            {
                Console.Write($" {track}, ");
            }
            Console.Write("To continue press: Enter");
            Console.ReadLine();

        }
        public void Confirm(PlayerTeam playerteam, Racers racers)
        {
            Console.WriteLine("Are you sure you want to simulate the race?");
            Console.WriteLine("1. Yes");
            Console.WriteLine("2. No");

            string input = Console.ReadLine();

            if (input == "1")
            {
                Console.WriteLine($"Your Team is {playerteam.teamName}");
                Console.WriteLine("Simulating...");
                int total = 30;

                for (int i = 0; i < total; i++)
                {
                    Console.Write("#");
                    Thread.Sleep(50);
                }
                Console.Clear();
                Race_Simulation race_Simulation = new Race_Simulation(playerteam, racers);
                race_Simulation.SimulateRace(playerteam, racers);
            }
            else if (input == "2")
            {
                Console.WriteLine("Simulation stopped!");
            }
        }
    }
}
