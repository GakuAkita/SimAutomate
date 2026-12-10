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
    /// <para>
    /// ユーザーがフローに置けるすべてのアクションの基底クラス。
    /// 表示文字列は Localization\Strings*.resx から取得する:
    ///   Step_[Type]（名前）、Prop_[Property] / Desc_[Type]_[Property]（プロパティパネル）。
    /// </para>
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
        /// <summary>
        /// New steps are enabled and have no comment.
        /// <para>新しいステップは有効で、コメントはない。</para>
        /// </summary>
        protected Step()
        {
            Enabled = true;
            Comment = "";
        }

        /// <summary>
        /// Name of the action in the current language, e.g. "Set variable".
        /// <para>現在の言語でのアクション名（例: "変数の設定"）。</para>
        /// </summary>
        [Browsable(false), XmlIgnore]
        public string Title { get { return L.T("Step_" + GetType().Name); } }

        /// <summary>
        /// One-line description of the configured action.
        /// <para>設定されたアクションの 1 行の説明。</para>
        /// </summary>
        [Browsable(false), XmlIgnore]
        public abstract string Summary { get; }

        public bool Enabled { get; set; }

        public string Comment { get; set; }

        /// <summary>
        /// Nested step lists (Then/Else, loop body).
        /// <para>入れ子のステップのリスト（Then/Else、ループ本体）。</para>
        /// </summary>
        public virtual IEnumerable<List<Step>> ChildLists() { return Enumerable.Empty<List<Step>>(); }

        /// <summary>
        /// Performs the action. Runs on a worker thread; throw an exception to report an error.
        /// <para>アクションを実行する。ワーカースレッドで動作する。エラーを報告するには例外を投げる。</para>
        /// </summary>
        public abstract void Execute(RunContext ctx);

        /// <summary>
        /// Static checks (syntax, names). Does not need variables.
        /// <para>静的なチェック（構文、名前）。変数は不要。</para>
        /// </summary>
        public virtual void Validate(List<string> errors) { }

        /// <summary>
        /// Adds an error if the expression has a syntax error. property is the name used in the message.
        /// <para>式に構文エラーがあればエラーを追加する。property はメッセージに使う名前。</para>
        /// </summary>
        protected static void CheckExpr(string property, string expr, List<string> errors)
        {
            try { Expr.Compile(expr); }
            catch (ExpressionException ex) { errors.Add(L.T("Prop_" + property) + ": " + ex.Message); }
        }

        /// <summary>
        /// Adds an error for each %expression% in the text that has a syntax error.
        /// <para>文字列中の %式% のうち、構文エラーがあるものごとにエラーを追加する。</para>
        /// </summary>
        protected static void CheckText(string property, string text, List<string> errors)
        {
            foreach (var e in Expr.EmbeddedExpressions(text))
            {
                try { Expr.Compile(e); }
                catch (ExpressionException ex) { errors.Add(L.T("Prop_" + property) + " (%" + e + "%): " + ex.Message); }
            }
        }

        /// <summary>
        /// Adds an error if the variable name is invalid.
        /// <para>変数名が無効ならエラーを追加する。</para>
        /// </summary>
        protected static void CheckName(string name, List<string> errors)
        {
            string err;
            if (!RunContext.IsValidName(name, out err)) errors.Add(err);
        }

        /// <summary>
        /// Returns the text, or the fallback if it is blank.
        /// <para>文字列を返す。空白のみなら代わりの値を返す。</para>
        /// </summary>
        protected static string Or(string s, string fallback)
        {
            return string.IsNullOrWhiteSpace(s) ? fallback : s;
        }
    }

    // ===================================================================== variables / 変数

    public class SetVariableStep : Step
    {
        /// <summary>
        /// Defaults to NewVar = 0.
        /// <para>既定値は NewVar = 0。</para>
        /// </summary>
        public SetVariableStep() { VariableName = "NewVar"; Value = "0"; }

        public override string Summary { get { return Or(VariableName, "?") + " = " + Or(Value, "?"); } }

        public string VariableName { get; set; }

        public string Value { get; set; }

        /// <summary>
        /// Evaluates the value and stores it in the variable.
        /// <para>値を評価して変数に格納する。</para>
        /// </summary>
        public override void Execute(RunContext ctx)
        {
            ctx.SetVariable(VariableName, ctx.Eval(Value));
        }

        /// <summary>
        /// Checks the variable name and the value expression.
        /// <para>変数名と値の式を確認する。</para>
        /// </summary>
        public override void Validate(List<string> errors)
        {
            CheckName(VariableName, errors);
            CheckExpr("Value", Value, errors);
        }
    }

    // ===================================================================== conditionals / 条件分岐

    public class IfStep : Step
    {
        /// <summary>
        /// Starts with no condition and empty branches.
        /// <para>条件なし、空の分岐で開始する。</para>
        /// </summary>
        public IfStep() { Condition = ""; Then = new List<Step>(); Else = new List<Step>(); }

        public override string Summary { get { return Or(Condition, L.T("Summary_ConditionRequired")); } }

        public string Condition { get; set; }

        [Browsable(false)] public List<Step> Then { get; set; }
        [Browsable(false)] public List<Step> Else { get; set; }

        /// <summary>
        /// The Then and Else branches.
        /// <para>Then と Else の分岐。</para>
        /// </summary>
        public override IEnumerable<List<Step>> ChildLists() { return new[] { Then, Else }; }

        /// <summary>
        /// Runs Then if the condition is true, otherwise Else.
        /// <para>条件が true なら Then を、そうでなければ Else を実行する。</para>
        /// </summary>
        public override void Execute(RunContext ctx)
        {
            ctx.RunBlock(Values.ToBool(ctx.Eval(Condition)) ? Then : Else);
        }

        /// <summary>
        /// Checks the condition expression.
        /// <para>条件式を確認する。</para>
        /// </summary>
        public override void Validate(List<string> errors) { CheckExpr("Condition", Condition, errors); }
    }

    // ===================================================================== loops / ループ

    public abstract class LoopStep : Step
    {
        /// <summary>
        /// Starts with an empty body.
        /// <para>空の本体で開始する。</para>
        /// </summary>
        protected LoopStep() { Body = new List<Step>(); }

        [Browsable(false)] public List<Step> Body { get; set; }

        /// <summary>
        /// The loop body.
        /// <para>ループ本体。</para>
        /// </summary>
        public override IEnumerable<List<Step>> ChildLists() { return new[] { Body }; }

        /// <summary>
        /// Runs the body once. Returns false if a Break was hit.
        /// <para>本体を 1 回実行する。Break に達した場合は false を返す。</para>
        /// </summary>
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
        /// <summary>
        /// Defaults to counting i from 1 to 10.
        /// <para>既定では i を 1 から 10 まで数える。</para>
        /// </summary>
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

        /// <summary>
        /// Counts from From to To (inclusive, up or down) and runs the body each time. The limits are evaluated once, at the start.
        /// <para>From から To まで（両端を含み、増加・減少どちらも可）数え、毎回本体を実行する。上限と下限は開始時に一度だけ評価する。</para>
        /// </summary>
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

        /// <summary>
        /// Checks the variable name and the From, To and Increment expressions.
        /// <para>変数名と、From、To、Increment の式を確認する。</para>
        /// </summary>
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
        /// <summary>
        /// Starts with no condition.
        /// <para>条件なしで開始する。</para>
        /// </summary>
        public WhileStep() { Condition = ""; }

        public override string Summary { get { return Or(Condition, L.T("Summary_ConditionRequired")); } }

        public string Condition { get; set; }

        /// <summary>
        /// Repeats the body while the condition is true; it is checked before each pass.
        /// <para>条件が true の間、本体を繰り返す。条件は毎回の実行前に確認する。</para>
        /// </summary>
        public override void Execute(RunContext ctx)
        {
            while (Values.ToBool(ctx.Eval(Condition)))
            {
                if (!RunBody(ctx)) break;
            }
        }

        /// <summary>
        /// Checks the condition expression.
        /// <para>条件式を確認する。</para>
        /// </summary>
        public override void Validate(List<string> errors) { CheckExpr("Condition", Condition, errors); }
    }

    public class BreakStep : Step
    {
        public override string Summary { get { return L.T("Summary_Break"); } }

        /// <summary>
        /// Leaves the innermost loop by throwing BreakSignal; an error outside a loop.
        /// <para>BreakSignal を投げて最も内側のループを抜ける。ループの外ではエラー。</para>
        /// </summary>
        public override void Execute(RunContext ctx)
        {
            if (ctx.LoopDepth == 0) throw new InvalidOperationException(L.F("Err_OutsideLoop", Title));
            throw new BreakSignal();
        }
    }

    public class ContinueStep : Step
    {
        public override string Summary { get { return L.T("Summary_Continue"); } }

        /// <summary>
        /// Skips to the next pass of the innermost loop by throwing ContinueSignal; an error outside a loop.
        /// <para>ContinueSignal を投げて最も内側のループの次の回へ進む。ループの外ではエラー。</para>
        /// </summary>
        public override void Execute(RunContext ctx)
        {
            if (ctx.LoopDepth == 0) throw new InvalidOperationException(L.F("Err_OutsideLoop", Title));
            throw new ContinueSignal();
        }
    }

    // ===================================================================== other / その他

    public class LogStep : Step
    {
        /// <summary>
        /// Defaults to the message "Hello".
        /// <para>既定のメッセージは "Hello"。</para>
        /// </summary>
        public LogStep() { Message = "Hello"; }

        public override string Summary { get { return Message; } }

        public string Message { get; set; }

        /// <summary>
        /// Writes the message to the output, with its %expression% parts filled in.
        /// <para>%式% 部分を埋め込んだメッセージを出力に書き込む。</para>
        /// </summary>
        public override void Execute(RunContext ctx) { ctx.WriteLog(ctx.Interpolate(Message)); }

        /// <summary>
        /// Checks the expressions inside the message.
        /// <para>メッセージ内の式を確認する。</para>
        /// </summary>
        public override void Validate(List<string> errors) { CheckText("Message", Message, errors); }
    }

    public class WaitStep : Step
    {
        /// <summary>
        /// Defaults to one second.
        /// <para>既定は 1 秒。</para>
        /// </summary>
        public WaitStep() { Milliseconds = "1000"; }

        public override string Summary { get { return Or(Milliseconds, "?") + " ms"; } }

        public string Milliseconds { get; set; }

        /// <summary>
        /// Waits for the given time; stopping the flow ends the wait immediately.
        /// <para>指定された時間だけ待つ。フローを停止すると待機はすぐに終わる。</para>
        /// </summary>
        public override void Execute(RunContext ctx)
        {
            double ms = Values.ToNumber(ctx.Eval(Milliseconds));
            if (ms > 0) ctx.Token.WaitHandle.WaitOne(TimeSpan.FromMilliseconds(Math.Min(ms, int.MaxValue)));
            ctx.Token.ThrowIfCancellationRequested();
        }

        /// <summary>
        /// Checks the duration expression.
        /// <para>待ち時間の式を確認する。</para>
        /// </summary>
        public override void Validate(List<string> errors) { CheckExpr("Milliseconds", Milliseconds, errors); }
    }

    public class MessageStep : Step
    {
        /// <summary>
        /// Defaults to the message "Hello" with the application name as caption.
        /// <para>既定はメッセージ "Hello"、タイトルはアプリケーション名。</para>
        /// </summary>
        public MessageStep() { Message = "Hello"; Caption = "SimAutomate"; }

        public override string Summary { get { return Message; } }

        public string Message { get; set; }

        public string Caption { get; set; }

        /// <summary>
        /// Shows the message box and waits until it is closed; writes to the output if no UI is attached.
        /// <para>メッセージボックスを表示し、閉じられるまで待つ。UI が接続されていなければ出力に書き込む。</para>
        /// </summary>
        public override void Execute(RunContext ctx)
        {
            string text = ctx.Interpolate(Message), caption = ctx.Interpolate(Caption);
            if (ctx.ShowMessage != null) ctx.ShowMessage(text, caption);
            else ctx.WriteLog(text);
        }

        /// <summary>
        /// Checks the expressions inside the message and the caption.
        /// <para>メッセージとタイトル内の式を確認する。</para>
        /// </summary>
        public override void Validate(List<string> errors)
        {
            CheckText("Message", Message, errors);
            CheckText("Caption", Caption, errors);
        }
    }
}
