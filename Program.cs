namespace Cs_week_4;

class Program
{
    
    static void Main(string[] args)
    {
        var filePath = args.Length > 0 ? args[0] : "FirstGenPokemon.csv";

    if (!File.Exists(filePath))
    {
        Console.ForegroundColor = ConsoleColor.Red;
        Console.WriteLine($"Finner ikke filen: {filePath}");
        Console.ResetColor();
        return;
    }
        
        var csvString = File.ReadAllLines(filePath);
        var pokeData = csvString.Skip(1).Select(csvString => new PokeData(csvString)).ToList();

        var csvStrings = File.ReadAllLines(filePath);
        var pokemons = csvStrings.Skip(1).Select(csvString => new PokeData(csvString)).ToList();

        // Start menyen med dataene dine
        PokemonMenu menu = new PokemonMenu(pokemons);
        menu.ShowMenu();
    }   
}
