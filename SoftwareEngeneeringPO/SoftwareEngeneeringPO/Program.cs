public class Program {
    public static void Main(String[] Args) {
        string script = Console.In.ReadToEnd();
        GameState game = new GameState();

        ScriptParser parser = new ScriptParser(script, 0);

        foreach (Command cmd in parser.commandList)
        {
            Console.WriteLine(cmd.ToString() + " " + string.Join(", ", cmd.arguments)); //for testing
            //cmd.Execute(game);
        }
    }
}

public class Character
{

}

public class GameState
{
    public Character character { get; set; }
}
