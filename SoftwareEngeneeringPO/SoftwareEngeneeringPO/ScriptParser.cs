using System.Threading.Channels;

public class ScriptParser
{
    private readonly string[] _script;

    public readonly List<Command> commandList;

    public ScriptParser(string script, int baseIndentation) 
        : this(script.Replace("\r\n", "\n").Replace("\r", "\n").Split("\n"), baseIndentation) //maak array door te splitten per new line. Rekening houden met filestructures van windows(?) en pass door aan de andere constructor
    {

    }
    public ScriptParser(string[] script, int baseIndentation)
    {
        Program.maxNesting = baseIndentation / 4 > Program.maxNesting ? baseIndentation / 4 : Program.maxNesting; //update maxNesting als de indentation groter is dan de huidige maxNesting.

        _script = script.Where(x => !string.IsNullOrEmpty(x)).ToArray(); //Remove empty lines
        commandList = GetCommmandList(baseIndentation); //get all commands
    }

    private List<Command> GetCommmandList(int baseIndentation)
    {
        List<Command> commandListBuilder = new List<Command>();

        for (int i = 0; i < _script.Length; i++) //voor elke entry in het gegeven script
        {
            Program.numberOfCommands += 1;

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
                    Program.numerOfRepeats += 1;

                    int times = int.Parse(line[1]); //hoe vaak moeten we het komende geindente block herhalen

                    //maak een nieuwe array aan strings die minstens evenveel indent hebben als baseindent

                    int startIndex = i + 1;

                    if (startIndex >= _script.Length
                        || _script[startIndex].TakeWhile(Char.IsWhiteSpace).Count() <= baseIndentation) throw new Exception("Repeat command must have a body.");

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