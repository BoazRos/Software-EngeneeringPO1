using System;
using System.IO;
using System.Collections.Generic;

interface IOption {
	void Execute();
}

public abstract class Option : IOption {
	public string[] IO; // Last element is output, the rest is input
	public abstract void Execute();
}

public class SelectExample : Option {
	Dictionary<string, string> examplePrograms = new Dictionary<string, string>();
	
	public SelectExample() {
		examplePrograms["basic"] = "Move 10 \n Turn right \n Move 10 \n Turn right \n Move 10 \n Turn right \n Move 10 \n Turn right \n";
	}

	public override void Execute() {
		Console.WriteLine("Choose of the examples");
		Console.WriteLine(examplePrograms.Keys);
		string input = Console.ReadLine();
		IO.Append(input);
	}
}

public class ImportFile : Option {
	public override void Execute() {
		Console.WriteLine("Input the filepath");
		string filePath = Console.ReadLine();
		string fileData = FileHandler.ReadFile(filePath);
		IO.Append(fileData);
	}
}

public class ExecuteProgram : Option {
    public override void Execute() {
        throw new NotImplementedException();
    }
}

public class CalculateMetrics : Option {
    public override void Execute() {
        throw new NotImplementedException();
    }
}