using NUnit.Framework;

namespace TestProject {
    [TestFixture]
    public class TestOption {
        [SetUp]
        public void Setup() {

        }
        [Test]
        public void RunTestsExecutedProgram() {
            string script1 = "Move 10 \n Turn right \n Move 10 \n Turn right \n Move 10 \n Turn right \n Move 10 \n Turn right \n";
            string expectedOutput1 = "Move 10, Turn right, Move 10, Turn right, Move 10, Turn right, Move 10, Turn right, \n End state (0, 0) facing east";
                          
            Assert.That(TestExecuteProgram(script1, expectedOutput1));

        }

        public bool TestExecuteProgram(string script, string expectedOutput) {
            ExecuteProgram executeProgramOption = new ExecuteProgram(script, GameState.GetInstance());
            executeProgramOption.Execute();
            string executedScript = executeProgramOption.output;
            return (executedScript == expectedOutput);
        }
    }
}