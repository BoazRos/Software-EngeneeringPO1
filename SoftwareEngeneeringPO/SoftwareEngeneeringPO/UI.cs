
using System.Linq;

public static class UI {
    
    public static void DisplayStartMenu() {   
        Console.WriteLine("Welkom bij ...");
    }

    public static T DisplayAndGetOptions<T>(Dictionary<string, T> dictionary) {
        string inputOptionString = "";
        while (!dictionary.Keys.Contains(inputOptionString)) {
            Console.WriteLine("Kies een van de volgende opties: \n");
            foreach (string option in dictionary.Keys) {
                Console.WriteLine(option + "\n");
            }
            inputOptionString = Console.ReadLine();
        }

        return dictionary[inputOptionString];
    }

    public static void DisplayOption(Option option) {
        Console.WriteLine(option.IO[^1]);
    }
}
