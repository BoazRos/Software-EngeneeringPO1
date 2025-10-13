public class Program {
    public static List<string> textTrace = new List<string>();
    public static GameState gameState = new GameState();
    public static int numberOfCommands = 0;
    public static int maxNesting = 0;
    public static int numerOfRepeats = 0;

    private static ScriptParser? parser;

    public static void Main(String[] Args) {
        string script = Console.In.ReadToEnd();

        try
        {
            ParseScript(script);

            ExecuteProgram();
            GetMetrics();
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
            Console.WriteLine(cmd.ToString()); //for testing
            //cmd.Execute(game);
        }*/

        Dictionary<string, Option> inputOptions = new Dictionary<string, Option>() {
            {"SelectExample", new SelectExample() },
            {"ImportFile" , new ImportFile() }
        };
        Dictionary<string, Option> outputOptions = new Dictionary<string, Option>() {
            {"ExecuteProgram", new ExecuteProgram()},
            {"CalculateMetrics", new CalculateMetrics()}
        };

        UI.DisplayStartMenu();

        Option inputOption = UI.DisplayAndGetOptions(inputOptions);
        inputOption.Execute();
        string input = inputOption.IO[-1];

        Option outputOption = UI.DisplayAndGetOptions(outputOptions);
        outputOption.IO[0] = input;
        outputOption.Execute();


    }

    private static void ParseScript(string script)
    {
        parser = new ScriptParser(script, 0);
    }
    private static void ExecuteProgram()
    {
        if (parser == null) throw new Exception("Script must not be empty.");
        if (parser.commandList.Count == 0) throw new Exception("No commands found.");

        foreach (Command cmd in parser.commandList)
        {
            cmd.Execute(gameState);
        }

        Console.WriteLine(string.Join(", ", textTrace) + ".");
        Console.WriteLine($"End state {gameState.character.position} facing {gameState.character.facing.ToString().ToLower()}");
    }
    private static void GetMetrics()
    {
        Console.WriteLine($"numberOfCommands {numberOfCommands}");
        Console.WriteLine($"maxNesting {maxNesting}");
        Console.WriteLine($"numerOfRepeats {numerOfRepeats}");
    }
}