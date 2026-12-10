using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using SimAutomate.Engine;
using SimAutomate.Model;

namespace SimAutomate.Tests
{
    /// <summary>
    /// Runs flows without the UI and checks the output and the variables.
    /// <para>UI なしでフローを実行し、出力と変数を確認する。</para>
    /// </summary>
    [TestClass]
    public class RunTests
    {
        private static RunContext NewContext(List<string> log)
        {
            return new RunContext(CancellationToken.None) { Log = log.Add };
        }

        private static object Var(RunContext ctx, string name)
        {
            return ctx.SnapshotVariables().First(kv => kv.Key == name).Value;
        }

        [TestMethod]
        public void SampleFlow_SumsEvenNumbersAndDoublesN()
        {
            var log = new List<string>();
            var ctx = NewContext(log);

            ctx.RunBlock(FlowDocument.CreateSample().Steps);

            Assert.AreEqual(30.0, Var(ctx, "total"));
            Assert.AreEqual(128.0, Var(ctx, "n"));
            // No ShowMessage callback, so the final message box text goes to the log.
            // ShowMessage コールバックがないので、最後のメッセージボックスの文字列はログに出力される。
            Assert.AreEqual("Done! Sum of even numbers 1..10 = 30, n = 128", log.Last());
        }

        [TestMethod]
        public void DisabledStep_IsSkipped()
        {
            var ctx = NewContext(new List<string>());
            var steps = new List<Step>
            {
                new SetVariableStep { VariableName = "x", Value = "1" },
                new SetVariableStep { VariableName = "x", Value = "2", Enabled = false },
            };

            ctx.RunBlock(steps);

            Assert.AreEqual(1.0, Var(ctx, "x"));
        }

        [TestMethod]
        public void BreakOutsideLoop_ThrowsFlowExceptionPointingAtStep()
        {
            var ctx = NewContext(new List<string>());
            var brk = new BreakStep();

            var ex = Assert.ThrowsException<FlowException>(() => ctx.RunBlock(new List<Step> { brk }));

            Assert.AreSame(brk, ex.Step);
        }

        [TestMethod]
        public void ForWithZeroIncrement_Fails()
        {
            var ctx = NewContext(new List<string>());
            var loop = new ForStep { Increment = "0" };

            Assert.ThrowsException<FlowException>(() => ctx.RunBlock(new List<Step> { loop }));
        }

        [TestMethod]
        public void ForCountingDown_RunsInclusive()
        {
            var log = new List<string>();
            var ctx = NewContext(log);
            var loop = new ForStep { From = "3", To = "1", Increment = "-1" };
            loop.Body.Add(new LogStep { Message = "%i%" });

            ctx.RunBlock(new List<Step> { loop });

            CollectionAssert.AreEqual(new[] { "3", "2", "1" }, log);
        }

        [TestMethod]
        public void CancelledToken_StopsRun()
        {
            var cts = new CancellationTokenSource();
            cts.Cancel();
            var ctx = new RunContext(cts.Token);

            Assert.ThrowsException<OperationCanceledException>(
                () => ctx.RunBlock(new List<Step> { new LogStep() }));
        }

        [DataTestMethod]
        [DataRow("total", true)]
        [DataRow("_x1", true)]
        [DataRow("", false)]
        [DataRow("1abc", false)]
        [DataRow("my var", false)]
        [DataRow("True", false)]
        [DataRow("and", false)]
        public void IsValidName(string name, bool expected)
        {
            string error;
            Assert.AreEqual(expected, RunContext.IsValidName(name, out error));
            Assert.AreEqual(expected, error == null);
        }
    }
}
