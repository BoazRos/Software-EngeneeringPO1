public class Program {
    public static void Main(String[] Args) {
        string script = Console.In.ReadToEnd();

        ScriptParser parser = new ScriptParser(script, 0);
        foreach (Command cmd in parser.commandList) //for testing
            Console.WriteLine(cmd.ToString());
    }
}

public class ScriptParser
{
    private readonly string[] _script;

    public readonly List<Command> commandList;

    public ScriptParser(string script, int baseIndentation)
    {
        script = script.Replace("\r\n", "\n").Replace("\r", "\n");
        _script = script.Split("\n"); //make array by splitting per new line
        commandList = GetCommmandList(baseIndentation); //get all commands
    }
    public ScriptParser(string[] script, int baseIndentation)
    {
        _script = script;
        commandList = GetCommmandList(baseIndentation); //get all commands
    }

    private List<Command> GetCommmandList(int baseIndentation)
    {
        List<Command> commandListBuilder = new List<Command>();

        for (int i = 0; i < _script.Length; i++) //voor elke entry in het gegeven script
        {
            string entry = _script[i].Trim(); //pak de line en trim zodat de eerste entry het commando wordt

            string[] line = entry.Split(' '); //maak een array van de entry. Eerste element is nu het commando, en de rest zijn de argumenten.

            switch (line[0]) //check het commando
            {
                case "Move":
                    commandListBuilder.Add(new MoveCommand(line[1..])); //add move command
                    break;

                case "Turn":
                    commandListBuilder.Add(new TurnCommand(line[1..])); //add turn command
                    break;

                case "Repeat":
                    int times = int.Parse(line[1]); //hoe vaak moeten we het komende geindente block herhalen

                    //maak een nieuwe array aan strings die minstens evenveel indent hebben als baseindent

                    int startIndex = i + 1;

                    while (i + 1 < _script.Length
                           && _script[i + 1].TakeWhile(Char.IsWhiteSpace).Count() > baseIndentation)
                    {
                        i++;
                    }

                    int endIndex = i + 1;

                    string[] blockScript = _script[startIndex..endIndex];

                    ScriptParser repeatParse = new ScriptParser(blockScript, baseIndentation + 4);

                    for (int j = 0; j < times; j++) {
                        commandListBuilder.AddRange(repeatParse.commandList);
                    }
                    break;

            }
        }

        return commandListBuilder;
    }
}

public class Character
{

}

public class GameState
{
    public Character character { get; set; }
}
