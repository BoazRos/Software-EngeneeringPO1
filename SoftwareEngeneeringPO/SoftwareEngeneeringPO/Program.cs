public class Program {
    public static void Main(String[] Args) {
        string script = Console.In.ReadToEnd();
        GameState game = new GameState();

        ScriptParser parser = new ScriptParser(script, 0);

        foreach (ICommand cmd in parser.commandList)
        {
            Console.WriteLine(cmd.ToString()); //for testing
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
