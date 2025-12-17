namespace F1_Manager
{
    internal class Program
    {
        static void Main()
        {
            Racers racers = new Racers();
            PlayerTeam playerteam = new PlayerTeam();
            Upgrades upgrades = new Upgrades();
            Tracks tracks = new Tracks();
            Race_Simulation race_Simulation = new Race_Simulation(playerteam, racers);

            MainMenu mainMenu = new MainMenu(race_Simulation, racers, playerteam, tracks, upgrades);
            mainMenu.ShowMainMenu();
        }
    }
}
