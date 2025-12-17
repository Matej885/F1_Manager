using System;

namespace F1_Manager
{
    public class MainMenu
    {
        private Race_Simulation race;
        private Racers racers;
        private PlayerTeam playerTeam;
        private Tracks tracks;
        private Upgrades upgrades;

        public int day = 1;

        public MainMenu(Race_Simulation race, Racers racers, PlayerTeam playerTeam, Tracks tracks, Upgrades upgrades)
        {
            this.upgrades = upgrades;
            this.tracks = tracks;
            this.race = race;
            this.racers = racers;
            this.playerTeam = playerTeam;
        }

        public void ShowMainMenu()
        {
            Game_Scenes game_Scenes = new Game_Scenes();
            game_Scenes.Startup();
            Game_Scenes.SetUp(playerTeam, tracks);

            while (true)
            {
                Console.Clear();
                Console.WriteLine($"Welcome to {playerTeam.teamName}");
                Console.WriteLine($"Day: {day}");
                Console.WriteLine($"{playerTeam.Money} $");
                Console.WriteLine("To simulate next day: Press Enter");
                Console.WriteLine("To see what upgrades you can do: Press 1");
                Console.WriteLine("To see your team stats: Press 2");
                Console.WriteLine("To simulate race: Press 3");
                Console.Write("Input: ");

                string input = Console.ReadLine();

                if (input == "1")
                {
                    Console.WriteLine("test");
                    Console.ReadKey();
                }
                else if (input == "2")
                {
                    Console.WriteLine($"{playerTeam.driver1name} have {playerTeam.pointsDriver1} pts");
                    Console.WriteLine($"{playerTeam.driver2name} have {playerTeam.pointsDriver2} pts");
                    Console.WriteLine($"Your overall points are: {playerTeam.TeamPoints} pts");
                    Console.WriteLine("To leave stats view, press Enter");
                    Console.ReadLine();
                }
                else if (input == "3")
                {
                    race.SimulateRace(playerTeam, racers);
                    Console.ReadKey();
                }
                else
                {
                    day++;
                }
            }
        }
    }
}
