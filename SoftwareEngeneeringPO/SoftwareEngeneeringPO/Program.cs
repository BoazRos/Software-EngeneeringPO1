public class Program {
    public static void Main(String[] Args) {
        string script = Console.In.ReadToEnd();
        GameState game = new GameState();
        ScriptParser parser = new ScriptParser(script, 0);

        /*foreach (ICommand cmd in parser.commandList)
        {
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
}

public class Character
{

}

public class GameState
{
    public Character character { get; set; }
}
