using System;
using System.Drawing;
using System.Threading;

namespace F1_Manager
{

    public class Race_Simulation(PlayerTeam playerTeam, Racers Racers)
    {
        public int points { get; set; }
        public int place { get; set; }
        public void SimulateRace(PlayerTeam playerTeam, Racers Racers)
        {
            List<string> raceResults = new List<string>();
            List<string> driversInRace = new List<string>();
            foreach (var driver in Racers.Drivers2025.AllDrivers)
            {
                int count = 0;
                for (int i = 0; i < driver.Rating; i++)
                {
                    driversInRace.Add(driver.Name);
                    count++;
                }
            }
            for (int j = 0; j < playerTeam.driver1rating; j++)
            {
                driversInRace.Add(playerTeam.driver1name);
            }
            for (int k = 0; k < playerTeam.driver2rating; k++)
            {
                driversInRace.Add(playerTeam.driver2name);
            }
            int racersfinished = 0;
            while (racersfinished < 20)
            {
                Random placerandomizer = new Random();
                int index = placerandomizer.Next(driversInRace.Count);
                string selectedDriver = driversInRace[index];
                if (raceResults.Contains(selectedDriver))
                {

                }
                else if (racersfinished == 20)
                {
                    break;
                }
                else
                {
                    raceResults.Add(selectedDriver);
                    racersfinished++;
                }
            }
            Console.WriteLine("Race is over! Here are the results:");
            place = 0;
            foreach (var driver in raceResults)
            {
                place++;
                int pts = 0;

                if (place == 1) pts = 25;
                else if (place == 2) pts = 18;
                else if (place == 3) pts = 15;
                else if (place == 4) pts = 12;
                else if (place == 5) pts = 10;
                else if (place == 6) pts = 8;
                else if (place == 7) pts = 6;
                else if (place == 8) pts = 4;
                else if (place == 9) pts = 2;
                else if (place == 10) pts = 1;
                else pts = 0;

                // pridanie bodov jazdcovi
                var found = Racers.Drivers2025.AllDrivers.Find(d => d.Name == driver);
                if (found != null)
                    found.points += pts;

                // pridanie bodov hráčovi
                if (driver == playerTeam.driver1name)
                    playerTeam.pointsDriver1 += pts;
                else if (driver == playerTeam.driver2name)
                    playerTeam.pointsDriver2 += pts;

                // vypis výsledku
                if (driver == playerTeam.driver1name || driver == playerTeam.driver2name)
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine($"{place}: {driver} (+{pts} pts)");
                }
                else
                {
                    Console.ResetColor();
                    Console.WriteLine($"{place}: {driver} (+{pts} pts)");
                    Thread.Sleep(500);
                }
            }

            // vypis tímové body
            Console.ResetColor();
            Console.WriteLine($"\nYour team points: {playerTeam.TeamPoints}");

        }
    }
}

