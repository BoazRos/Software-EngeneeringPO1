public class Program {
    public static void Main(String[] Args) {
        GameState gameState = new GameState();

        Dictionary<string, Option> inputOptions = new Dictionary<string, Option>() {
                {"SelectExample", new SelectExample() },
                {"ImportFile" , new ImportFile(new TextFileHandler()) }
        };

        UI.DisplayStartMenu();
        Option inputOption = UI.DisplayAndGetOptions(inputOptions);
        inputOption.Execute();
        string script = inputOption.output;

        Dictionary<string, Option> outputOptions = new Dictionary<string, Option>() {
                {"ExecuteProgram", new ExecuteProgram(script, gameState)},
                {"CalculateMetrics", new CalculateMetrics(script)}
        };
        
        Option outputOption = UI.DisplayAndGetOptions(outputOptions);
        outputOption.Execute();

        string output = outputOption.output;
        Console.WriteLine(output);
        }
}