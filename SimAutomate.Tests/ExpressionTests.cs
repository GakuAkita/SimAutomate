using System;
using System.Collections.Generic;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using SimAutomate.Engine;

namespace SimAutomate.Tests
{
    [TestClass]
    public class ExpressionTests
    {
        private static Dictionary<string, object> Vars()
        {
            return new Dictionary<string, object>(StringComparer.OrdinalIgnoreCase)
            {
                { "x", 5.0 },
                { "name", "Sim" },
            };
        }

        private static object Eval(string expr)
        {
            return Expr.Evaluate(expr, Vars());
        }

        [DataTestMethod]
        [DataRow("1 + 2 * 3", 7.0)]
        [DataRow("(1 + 2) * 3", 9.0)]
        [DataRow("10 % 4", 2.0)]
        [DataRow("-x + 1", -4.0)]
        [DataRow("X * 2", 10.0)]          // variable names ignore case / 変数名は大文字と小文字を区別しない
        [DataRow("round(2.5)", 3.0)]      // midpoint rounds away from zero / ちょうど中間の値は 0 から遠い方へ丸める
        [DataRow("max(1, x, 3)", 5.0)]
        [DataRow("len(name)", 3.0)]
        public void Arithmetic(string expr, double expected)
        {
            Assert.AreEqual(expected, Eval(expr));
        }

        [DataTestMethod]
        [DataRow("x > 3 and x < 10", true)]
        [DataRow("x == 5", true)]
        [DataRow("x = 5", true)]          // a single = also compares / = 1 つでも比較になる
        [DataRow("x <> 5", false)]
        [DataRow("not (x > 3)", false)]
        [DataRow("\"10\" == 10", true)]   // numeric text compares as a number / 数値を表す文字列は数値として比較する
        [DataRow("contains(name, \"im\")", true)]
        public void Comparisons(string expr, bool expected)
        {
            Assert.AreEqual(expected, Eval(expr));
        }

        [TestMethod]
        public void Plus_JoinsTextWhenEitherSideIsText()
        {
            Assert.AreEqual("Sim5", Eval("name + x"));
            Assert.AreEqual("SIM", Eval("upper(name)"));
        }

        [TestMethod]
        public void Interpolate_FillsExpressionsAndKeepsDoublePercent()
        {
            Assert.AreEqual("x is 5, 100%", Expr.Interpolate("x is %x%, 100%%", Vars()));
            Assert.AreEqual("unclosed % sign", Expr.Interpolate("unclosed % sign", Vars()));
        }

        [DataTestMethod]
        [DataRow("")]
        [DataRow("1 +")]
        [DataRow("(1 + 2")]
        [DataRow("\"open")]
        [DataRow("nosuchfunc(1)")]
        [DataRow("1 $ 2")]
        public void SyntaxErrors_ThrowExpressionException(string expr)
        {
            Assert.ThrowsException<ExpressionException>(() => Expr.Compile(expr));
        }

        [DataTestMethod]
        [DataRow("undefinedVar + 1")]
        [DataRow("x / 0")]
        [DataRow("num(\"abc\")")]
        public void RuntimeErrors_ThrowExpressionException(string expr)
        {
            Assert.ThrowsException<ExpressionException>(() => Eval(expr));
        }
    }
}
