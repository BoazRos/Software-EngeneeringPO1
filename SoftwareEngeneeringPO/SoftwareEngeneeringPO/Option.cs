using System.Linq;

public abstract class Option {
	public List<string> IO = new(); // Last element is output, the rest is input
	public abstract void Execute();
}

public class SelectExample : Option {
	Dictionary<string, string> examplePrograms = new Dictionary<string, string>();
	
	public SelectExample() {
		examplePrograms["basic"] = "Move 10 \n Turn right \n Move 10 \n Turn right \n Move 10 \n Turn right \n Move 10 \n Turn right \n";
	}

	public override void Execute() {
		Console.WriteLine("Choose of the examples");
		string program = UI.DisplayAndGetOptions(examplePrograms);
		IO.Add(program);
	}
}

public class ImportFile : Option {
	public override void Execute() {
		Console.WriteLine("Input the filepath");
		string filePath = Console.ReadLine();
		string fileData = FileHandler.ReadFile(filePath);
		IO.Add(fileData);
	}
}

public class ExecuteProgram : Option {
    public override void Execute() {
        ScriptParser parser = new ScriptParser(IO[0]);
		GameState gameState = GameState.GetInstance();
		if (parser == null) throw new Exception("Script must not be empty.");
        if (parser.commandList.Count == 0) throw new Exception("No commands found.");

		string output = string.Join(", ", parser.commandList) + ".";
        foreach (ICommand cmd in parser.commandList) {
            cmd.Execute();
        }

        output += $"\nEnd state {gameState.character.position} facing {gameState.character.facing.ToString().ToLower()}.";
		IO.Add(output);
    }
}

public class CalculateMetrics : Option {
    public override void Execute() {
        ScriptParser parser = new ScriptParser(IO[0]);
		int[] metrics = parser.GetMetricsList();

		string output = $"No. of commands: {metrics[0]}\nMax nesting: {metrics[1]}\nNo. of repeats {metrics[2]}\n";
		IO.Add(output);
    }
    
}