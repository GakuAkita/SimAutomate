using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Xml.Serialization;
using SimAutomate.Engine;
using SimAutomate.Localization;

namespace SimAutomate.Model
{
    /// <summary>
    /// Base class of every action a user can put in a flow.
    /// Display texts come from Localization\Strings*.resx:
    ///   Step_[Type] (name), Prop_[Property] / Desc_[Type]_[Property] (Properties panel).
    /// </summary>
    [XmlInclude(typeof(SetVariableStep))]
    [XmlInclude(typeof(IfStep))]
    [XmlInclude(typeof(ForStep))]
    [XmlInclude(typeof(WhileStep))]
    [XmlInclude(typeof(BreakStep))]
    [XmlInclude(typeof(ContinueStep))]
    [XmlInclude(typeof(LogStep))]
    [XmlInclude(typeof(WaitStep))]
    [XmlInclude(typeof(MessageStep))]
    [TypeDescriptionProvider(typeof(LocalizedTypeDescriptionProvider))]
    public abstract class Step
    {
        /// <summary>New steps are enabled and have no comment.</summary>
        protected Step()
        {
            Enabled = true;
            Comment = "";
        }

        /// <summary>Name of the action in the current language, e.g. "Set variable".</summary>
        [Browsable(false), XmlIgnore]
        public string Title { get { return L.T("Step_" + GetType().Name); } }

        /// <summary>One-line description of the configured action.</summary>
        [Browsable(false), XmlIgnore]
        public abstract string Summary { get; }

        public bool Enabled { get; set; }

        public string Comment { get; set; }

        /// <summary>Nested step lists (Then/Else, loop body).</summary>
        public virtual IEnumerable<List<Step>> ChildLists() { return Enumerable.Empty<List<Step>>(); }

        /// <summary>Performs the action. Runs on a worker thread; throw an exception to report an error.</summary>
        public abstract void Execute(RunContext ctx);

        /// <summary>Static checks (syntax, names). Does not need variables.</summary>
        public virtual void Validate(List<string> errors) { }

        /// <summary>Adds an error if the expression has a syntax error. property is the name used in the message.</summary>
        protected static void CheckExpr(string property, string expr, List<string> errors)
        {
            try { Expr.Compile(expr); }
            catch (ExpressionException ex) { errors.Add(L.T("Prop_" + property) + ": " + ex.Message); }
        }

        /// <summary>Adds an error for each %expression% in the text that has a syntax error.</summary>
        protected static void CheckText(string property, string text, List<string> errors)
        {
            foreach (var e in Expr.EmbeddedExpressions(text))
            {
                try { Expr.Compile(e); }
                catch (ExpressionException ex) { errors.Add(L.T("Prop_" + property) + " (%" + e + "%): " + ex.Message); }
            }
        }

        /// <summary>Adds an error if the variable name is invalid.</summary>
        protected static void CheckName(string name, List<string> errors)
        {
            string err;
            if (!RunContext.IsValidName(name, out err)) errors.Add(err);
        }

        /// <summary>Returns the text, or the fallback if it is blank.</summary>
        protected static string Or(string s, string fallback)
        {
            return string.IsNullOrWhiteSpace(s) ? fallback : s;
        }
    }

    // ===================================================================== variables

    public class SetVariableStep : Step
    {
        /// <summary>Defaults to NewVar = 0.</summary>
        public SetVariableStep() { VariableName = "NewVar"; Value = "0"; }

        public override string Summary { get { return Or(VariableName, "?") + " = " + Or(Value, "?"); } }

        public string VariableName { get; set; }

        public string Value { get; set; }

        /// <summary>Evaluates the value and stores it in the variable.</summary>
        public override void Execute(RunContext ctx)
        {
            ctx.SetVariable(VariableName, ctx.Eval(Value));
        }

        /// <summary>Checks the variable name and the value expression.</summary>
        public override void Validate(List<string> errors)
        {
            CheckName(VariableName, errors);
            CheckExpr("Value", Value, errors);
        }
    }

    // ===================================================================== conditionals

    public class IfStep : Step
    {
        /// <summary>Starts with no condition and empty branches.</summary>
        public IfStep() { Condition = ""; Then = new List<Step>(); Else = new List<Step>(); }

        public override string Summary { get { return Or(Condition, L.T("Summary_ConditionRequired")); } }

        public string Condition { get; set; }

        [Browsable(false)] public List<Step> Then { get; set; }
        [Browsable(false)] public List<Step> Else { get; set; }

        /// <summary>The Then and Else branches.</summary>
        public override IEnumerable<List<Step>> ChildLists() { return new[] { Then, Else }; }

        /// <summary>Runs Then if the condition is true, otherwise Else.</summary>
        public override void Execute(RunContext ctx)
        {
            ctx.RunBlock(Values.ToBool(ctx.Eval(Condition)) ? Then : Else);
        }

        /// <summary>Checks the condition expression.</summary>
        public override void Validate(List<string> errors) { CheckExpr("Condition", Condition, errors); }
    }

    // ===================================================================== loops

    public abstract class LoopStep : Step
    {
        /// <summary>Starts with an empty body.</summary>
        protected LoopStep() { Body = new List<Step>(); }

        [Browsable(false)] public List<Step> Body { get; set; }

        /// <summary>The loop body.</summary>
        public override IEnumerable<List<Step>> ChildLists() { return new[] { Body }; }

        /// <summary>Runs the body once. Returns false if a Break was hit.</summary>
        protected bool RunBody(RunContext ctx)
        {
            ctx.LoopDepth++;
            try { ctx.RunBlock(Body); }
            catch (BreakSignal) { return false; }
            catch (ContinueSignal) { }
            finally { ctx.LoopDepth--; }
            ctx.Token.ThrowIfCancellationRequested();
            return true;
        }
    }

    public class ForStep : LoopStep
    {
        /// <summary>Defaults to counting i from 1 to 10.</summary>
        public ForStep() { VariableName = "i"; From = "1"; To = "10"; Increment = "1"; }

        public override string Summary
        {
            get
            {
                string name = Or(VariableName, "?"), from = Or(From, "?"), to = Or(To, "?");
                return Increment == "1"
                    ? L.F("Summary_For", name, from, to)
                    : L.F("Summary_ForStep", name, from, to, Or(Increment, "?"));
            }
        }

        public string VariableName { get; set; }

        public string From { get; set; }

        public string To { get; set; }

        public string Increment { get; set; }

        /// <summary>Counts from From to To (inclusive, up or down) and runs the body each time. The limits are evaluated once, at the start.</summary>
        public override void Execute(RunContext ctx)
        {
            double from = Values.ToNumber(ctx.Eval(From));
            double to = Values.ToNumber(ctx.Eval(To));
            double inc = Values.ToNumber(ctx.Eval(Increment));
            if (inc == 0) throw new InvalidOperationException(L.T("Err_IncrementZero"));
            for (double v = from; inc > 0 ? v <= to : v >= to; v += inc)
            {
                ctx.SetVariable(VariableName, v);
                if (!RunBody(ctx)) break;
            }
        }

        /// <summary>Checks the variable name and the From, To and Increment expressions.</summary>
        public override void Validate(List<string> errors)
        {
            CheckName(VariableName, errors);
            CheckExpr("From", From, errors);
            CheckExpr("To", To, errors);
            CheckExpr("Increment", Increment, errors);
        }
    }

    public class WhileStep : LoopStep
    {
        /// <summary>Starts with no condition.</summary>
        public WhileStep() { Condition = ""; }

        public override string Summary { get { return Or(Condition, L.T("Summary_ConditionRequired")); } }

        public string Condition { get; set; }

        /// <summary>Repeats the body while the condition is true; it is checked before each pass.</summary>
        public override void Execute(RunContext ctx)
        {
            while (Values.ToBool(ctx.Eval(Condition)))
            {
                if (!RunBody(ctx)) break;
            }
        }

        /// <summary>Checks the condition expression.</summary>
        public override void Validate(List<string> errors) { CheckExpr("Condition", Condition, errors); }
    }

    public class BreakStep : Step
    {
        public override string Summary { get { return L.T("Summary_Break"); } }

        /// <summary>Leaves the innermost loop by throwing BreakSignal; an error outside a loop.</summary>
        public override void Execute(RunContext ctx)
        {
            if (ctx.LoopDepth == 0) throw new InvalidOperationException(L.F("Err_OutsideLoop", Title));
            throw new BreakSignal();
        }
    }

    public class ContinueStep : Step
    {
        public override string Summary { get { return L.T("Summary_Continue"); } }

        /// <summary>Skips to the next pass of the innermost loop by throwing ContinueSignal; an error outside a loop.</summary>
        public override void Execute(RunContext ctx)
        {
            if (ctx.LoopDepth == 0) throw new InvalidOperationException(L.F("Err_OutsideLoop", Title));
            throw new ContinueSignal();
        }
    }

    // ===================================================================== other

    public class LogStep : Step
    {
        /// <summary>Defaults to the message "Hello".</summary>
        public LogStep() { Message = "Hello"; }

        public override string Summary { get { return Message; } }

        public string Message { get; set; }

        /// <summary>Writes the message to the output, with its %expression% parts filled in.</summary>
        public override void Execute(RunContext ctx) { ctx.WriteLog(ctx.Interpolate(Message)); }

        /// <summary>Checks the expressions inside the message.</summary>
        public override void Validate(List<string> errors) { CheckText("Message", Message, errors); }
    }

    public class WaitStep : Step
    {
        /// <summary>Defaults to one second.</summary>
        public WaitStep() { Milliseconds = "1000"; }

        public override string Summary { get { return Or(Milliseconds, "?") + " ms"; } }

        public string Milliseconds { get; set; }

        /// <summary>Waits for the given time; stopping the flow ends the wait immediately.</summary>
        public override void Execute(RunContext ctx)
        {
            double ms = Values.ToNumber(ctx.Eval(Milliseconds));
            if (ms > 0) ctx.Token.WaitHandle.WaitOne(TimeSpan.FromMilliseconds(Math.Min(ms, int.MaxValue)));
            ctx.Token.ThrowIfCancellationRequested();
        }

        /// <summary>Checks the duration expression.</summary>
        public override void Validate(List<string> errors) { CheckExpr("Milliseconds", Milliseconds, errors); }
    }

    public class MessageStep : Step
    {
        /// <summary>Defaults to the message "Hello" with the application name as caption.</summary>
        public MessageStep() { Message = "Hello"; Caption = "SimAutomate"; }

        public override string Summary { get { return Message; } }

        public string Message { get; set; }

        public string Caption { get; set; }

        /// <summary>Shows the message box and waits until it is closed; writes to the output if no UI is attached.</summary>
        public override void Execute(RunContext ctx)
        {
            string text = ctx.Interpolate(Message), caption = ctx.Interpolate(Caption);
            if (ctx.ShowMessage != null) ctx.ShowMessage(text, caption);
            else ctx.WriteLog(text);
        }

        /// <summary>Checks the expressions inside the message and the caption.</summary>
        public override void Validate(List<string> errors)
        {
            CheckText("Message", Message, errors);
            CheckText("Caption", Caption, errors);
        }
    }
}
