namespace Cs_week_4
{
    public class PokemonMenu
    {
        private List<PokeData> pokedex;

        public PokemonMenu(List<PokeData> pokedex)
        {
            this.pokedex = pokedex;
        }

        public void ShowMenu()
        {
            bool running = true;

            while (running)
            {
                Console.Clear();
                Console.WriteLine(@"
 /$$$$$$$           /$$                       /$$                    
| $$__  $$         | $$                      | $$                    
| $$  \ $$ /$$$$$$ | $$   /$$  /$$$$$$   /$$$$$$$  /$$$$$$  /$$   /$$
| $$$$$$$//$$__  $$| $$  /$$/ /$$__  $$ /$$__  $$ /$$__  $$|  $$ /$$/
| $$____/| $$  \ $$| $$$$$$/ | $$$$$$$$| $$  | $$| $$$$$$$$ \  $$$$/ 
| $$     | $$  | $$| $$_  $$ | $$_____/| $$  | $$| $$_____/  >$$  $$ 
| $$     |  $$$$$$/| $$ \  $$|  $$$$$$$|  $$$$$$$|  $$$$$$$ /$$/\  $$
|__/      \______/ |__/  \__/ \_______/ \_______/ \_______/|__/  \__/");
                Console.WriteLine("=== Pokémon Sorteringsmeny ===");
                Console.WriteLine("1. Sortert etter Number");
                Console.WriteLine("2. Sortert etter Name");
                Console.WriteLine("3. Sortert etter Type");
                Console.WriteLine("4. Sortert etter Base StatsTotal");
                Console.WriteLine("5. Sortert etter Capture Rate");
                Console.WriteLine("6. Sortert etter Legendary Status");
                Console.WriteLine("7. Sortert etter Height (m)");
                Console.WriteLine("8. Avslutt programmet");
                Console.Write("\nVelg en handling (1-8): ");

                string choice = Console.ReadLine() ?? string.Empty;
                IEnumerable<PokeData> sortedList = pokedex;

                switch (choice)
                {
                    case "1":
                        sortedList = pokedex.OrderBy(p => p.Number);
                        break;
                    case "2":
                        sortedList = pokedex.OrderBy(p => p.Name);
                        break;
                    case "3":
                        sortedList = pokedex.OrderBy(p => p.Type1);
                        break;
                    case "4":
                        sortedList = pokedex.OrderByDescending(p => p.Base_Total);
                        break;
                    case "5":
                        sortedList = pokedex.OrderByDescending(p => p.Capt_Rate);
                        break;
                    case "6":
                        sortedList = pokedex.OrderByDescending(p => p.Legendary);
                        break;
                    case "7":
                        sortedList = pokedex.OrderByDescending(p => p.Height_m);
                        break;
                    case "8":
                        Console.WriteLine("Avslutter...");
                        running = false;
                        continue;
                    default:
                        Console.WriteLine("Ugyldig valg, prøv igjen. Velg fra 1 til 8.");
                        continue;
                }

                // Liten “fake loading”-effekt
                Console.Write("Sorterer");
                for (int i = 0; i < 3; i++)
                {
                    Thread.Sleep(400);
                    Console.Write(".");
                }

                Console.WriteLine("\n\n--- Sortert Pokémon Liste ---");
                foreach (var pokemon in sortedList.Take(151))
                {
                    Console.WriteLine($"{pokemon.Number} - {pokemon.Name} ({pokemon.Type1}) | Base: {pokemon.Base_Total} | CaptRate: {pokemon.Capt_Rate} | Legendary: {pokemon.Legendary} | Height: {pokemon.Height_m}");
                }

                Console.WriteLine("\nPress en tast til å gå tilbake til menyen...");
                Console.ReadKey();
            }
        }
    }


}
