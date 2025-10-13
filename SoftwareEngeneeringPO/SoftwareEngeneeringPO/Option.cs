using System;
using System.IO;
using System.Collections.Generic;

interface IOption {
	void Execute();
}

public abstract class Option : IOption {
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
        ScriptParser parser = ScriptParser.ParseScript(IO[0]);
		GameState gameState = new GameState();
		if (parser == null) throw new Exception("Script must not be empty.");
        if (parser.commandList.Count == 0) throw new Exception("No commands found.");

		string output = "";
        foreach (Command cmd in parser.commandList) {
            cmd.Execute(gameState);
			output += cmd.ToString() + ", ";
        }

        output += $"\n End state {gameState.character.position} facing {gameState.character.facing.ToString().ToLower()}";
		IO.Add(output);
    }
}

public class CalculateMetrics : Option {
    public override void Execute() {
        ScriptParser parser = ScriptParser.ParseScript(IO[0]);
		int[] metrics = parser.GetMetricsList();

		string output = $"No. of commands: {metrics[0]}\nMax nesting: {metrics[1]}\nNo. of repeats {metrics[2]}\n";
		IO.Add(output);
    }
    
}