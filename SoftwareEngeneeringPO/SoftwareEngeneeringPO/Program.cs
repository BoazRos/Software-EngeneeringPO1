public class Program {
    static Dictionary<string, Option> inputOptions = new Dictionary<string, Option>() {
                    {"SelectExample", new SelectExample() },
                    {"ImportFile" , new ImportFile() }
            };
    static Dictionary<string, Option> outputOptions = new Dictionary<string, Option>() {
                    {"ExecuteProgram", new ExecuteProgram()},
                    {"CalculateMetrics", new CalculateMetrics()}
            };
    public static void Main(String[] Args) {
        UI.DisplayStartMenu();

        Option inputOption = UI.DisplayAndGetOptions(inputOptions);
        inputOption.Execute();
        string input = inputOption.IO[^1];

        Option outputOption = UI.DisplayAndGetOptions(outputOptions);
        outputOption.IO.Add(input);
        outputOption.Execute();

        string output = outputOption.IO[^1];
        Console.WriteLine(output);
        }
}