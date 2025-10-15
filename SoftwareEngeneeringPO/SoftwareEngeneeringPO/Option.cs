public abstract class Option{
	public string output;
	public abstract void Execute();
}

public class SelectExample : Option {
	Dictionary<string, string> examplePrograms = new Dictionary<string, string>();
	
	public SelectExample() {
		examplePrograms["basic"] = "Move 10 \n Turn right \n Move 10 \n Turn right \n Move 10 \n Turn right \n Move 10 \n Turn right \n";
		examplePrograms["advanced"] = "Repeat 4 times\r\n    Move 10\r\n    Turn right";
		examplePrograms["expert"] = "Move 5\r\nTurn left\r\nTurn left\r\nMove 3\r\nTurn right\r\nRepeat 3 times\r\n    Move 1\r\n    Turn right\r\n    Repeat 5 times\r\n        Move 2\r\nTurn left";
	}

	public override void Execute() {
		Console.WriteLine("Choose of the examples");
		string program = UI.DisplayAndGetOptions(examplePrograms);
		output = program;
	}
}

public class ImportFile : Option {
	private IFileHandler fileHandler;
	public ImportFile(IFileHandler fileHandler) {
		this.fileHandler = fileHandler;
    }

    public override void Execute() {
		bool succes = false;
		string fileData = "";
        
		while (!succes) {
            try {
                Console.WriteLine("Input the filepath");
                string filePath = Console.ReadLine();
                fileData = fileHandler.ReadFile(filePath);
				succes = true;	
            } catch {
                Console.WriteLine("Something went wrong. Make sure the filePath is in this format: C:\\Users\\Desktop\\test.txt (without quotationmarks)");
            }
		}

		output = fileData;
	}
}

public class ExecuteProgram : Option {
	GameState gameState;
	private string script;
	public ExecuteProgram(string script, GameState gameState) {
		this.script = script;
		this.gameState = gameState;
    }

    public override void Execute() {
		ScriptParser parser = new ScriptParser(script);
		if (parser == null) throw new Exception("Script must not be empty.");
        if (parser.commandList.Count == 0) throw new Exception("No commands found.");

		string outputData = "";
        for(int i = 0; i < parser.commandList.Count; i++) {
			parser.commandList[i].Execute();
			outputData += parser.commandList[i].ToString();
			if(i < parser.commandList.Count - 1) {
				outputData += ", ";
			}
        }

        outputData += $"\n End state {gameState.character.position} facing {gameState.character.facing.ToString().ToLower()}";
		output = outputData;
    }
}

public class CalculateMetrics : Option {
	string script;
	public CalculateMetrics(string script) {
		this.script = script;
    }
    public override void Execute() {
        ScriptParser parser = new ScriptParser(script);
		int[] metrics = parser.GetMetricsList();

		output = $"No. of commands: {metrics[0]}\nMax nesting: {metrics[1]}\nNo. of repeats {metrics[2]}\n";
    }
    
}