using NUnit.Framework;

namespace TestProject {
    [TestFixture]
    public class TestOption {
        [SetUp]
        public void Setup() {

        }

        [Test]
        public void TestExecuteProgramBasic() {
            string script = "Move 10 \n Turn right \n Move 10 \n Turn right \n Move 10 \n Turn right \n Move 10 \n Turn right";
            string expectedOutput = "Move 10, Turn right, Move 10, Turn right, Move 10, Turn right, Move 10, Turn right\n End state (0, 0) facing east";
            Assert.That(TestExecuteProgram(script, expectedOutput));
        }

        [Test]
        public void TestExecuteProgramAdvanced() {
            string script = "Repeat 4 times\r\n    Move 10\r\n    Turn right";
            string expectedOutput = "Move 10, Turn right, Move 10, Turn right, Move 10, Turn right, Move 10, Turn right, \n End state (0, 0) facing east";
            Assert.That(TestExecuteProgram(script, expectedOutput));
        }

        public bool TestExecuteProgram(string script, string expectedOutput) {
            ExecuteProgram executeProgramOption = new ExecuteProgram(script, GameState.GetInstance());
            executeProgramOption.Execute();
            string executedScript = executeProgramOption.output;
            return (executedScript == expectedOutput);
        }
    }    

    public class TestCommands {
        [SetUp]
        public void Setup() {

        }

        [Test]
        public void TestMoveCommand1() {
            TestMoveCommand(10);
            TestMoveCommand(1000);
            TestMoveCommand(-10);

        }
        public void TestMoveCommand(int steps) {
            GameState.GetInstance().character.position = (0, 0);
            GameState.GetInstance().character.facing = Direction.North;
            
            MoveCommand moveCommand = new MoveCommand(new string[] {steps.ToString()});
            moveCommand.Execute();

            Assert.That(GameState.GetInstance().character.position == (0, steps));
            GameState.GetInstance().character.position = (0, 0);
        }

    }
}