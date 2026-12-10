using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using System.Threading;
using SimAutomate.Localization;
using SimAutomate.Model;

namespace SimAutomate.Engine
{
    /// <summary>
    /// A step failed while running. Carries the step so the UI can point at it.
    /// <para>実行中にステップが失敗した。UI がそのステップを示せるよう、ステップを保持する。</para>
    /// </summary>
    public class FlowException : Exception
    {
        public Step Step { get; private set; }
        /// <summary>
        /// Wraps the original error together with the step that caused it.
        /// <para>元のエラーを、その原因となったステップと一緒に包む。</para>
        /// </summary>
        public FlowException(Step step, string message, Exception inner) : base(message, inner) { Step = step; }
    }

    /// <summary>
    /// Thrown by Break / Continue steps and caught by the enclosing loop.
    /// <para>Break / Continue ステップが投げ、それを囲むループが捕捉する。</para>
    /// </summary>
    public abstract class LoopSignal : Exception { }
    public sealed class BreakSignal : LoopSignal { }
    public sealed class ContinueSignal : LoopSignal { }

    /// <summary>
    /// Holds the state of one run: variables, cancellation, callbacks to the UI.
    /// <para>1 回の実行の状態を保持する: 変数、キャンセル、UI へのコールバック。</para>
    /// </summary>
    public class RunContext
    {
        private static readonly Regex NameRegex = new Regex(@"^[\p{L}_][\p{L}\p{Nd}_]*$");
        private static readonly string[] Reserved = { "true", "false", "and", "or", "not" };

        private readonly Dictionary<string, object> _vars = new Dictionary<string, object>(StringComparer.OrdinalIgnoreCase);
        private readonly object _varLock = new object();
        private volatile Step _current;
        private volatile int _stepDelayMs;

        /// <summary>
        /// Creates the state for one run; the token is used to stop it.
        /// <para>1 回の実行用の状態を作成する。トークンは実行の停止に使う。</para>
        /// </summary>
        public RunContext(CancellationToken token) { Token = token; }

        public CancellationToken Token { get; private set; }
        public Step CurrentStep { get { return _current; } }
        public int StepDelayMs { get { return _stepDelayMs; } set { _stepDelayMs = value; } }
        public int LoopDepth { get; set; }

        /// <summary>
        /// Called (on the worker thread) to write a line to the output.
        /// <para>出力に 1 行書き込むときに（ワーカースレッド上で）呼ばれる。</para>
        /// </summary>
        public Action<string> Log { get; set; }

        /// <summary>
        /// Called (on the worker thread) to show a message box; must marshal to the UI.
        /// <para>メッセージボックスを表示するときに（ワーカースレッド上で）呼ばれる。UI スレッドへマーシャリングする必要がある。</para>
        /// </summary>
        public Action<string, string> ShowMessage { get; set; }

        /// <summary>
        /// Checks a variable name. If it is invalid, error holds the translated reason.
        /// <para>変数名を確認する。無効な場合、error に翻訳済みの理由が入る。</para>
        /// </summary>
        public static bool IsValidName(string name, out string error)
        {
            error = null;
            if (string.IsNullOrWhiteSpace(name)) error = L.T("Err_NameRequired");
            else if (!NameRegex.IsMatch(name)) error = L.F("Err_NameInvalid", name);
            else if (Reserved.Contains(name, StringComparer.OrdinalIgnoreCase)) error = L.F("Err_NameReserved", name);
            return error == null;
        }

        /// <summary>
        /// Runs the enabled steps in order, with the step delay before each. Errors are rethrown as FlowException.
        /// <para>有効なステップを順番に実行する。各ステップの前にステップ間の待ち時間を入れる。エラーは FlowException として再スローする。</para>
        /// </summary>
        public void RunBlock(List<Step> steps)
        {
            foreach (var step in steps)
            {
                if (!step.Enabled) continue;
                Token.ThrowIfCancellationRequested();
                _current = step;
                int delay = _stepDelayMs;
                if (delay > 0) Token.WaitHandle.WaitOne(delay);
                Token.ThrowIfCancellationRequested();
                try
                {
                    step.Execute(this);
                }
                catch (LoopSignal) { throw; }
                catch (OperationCanceledException) { throw; }
                catch (FlowException) { throw; }
                catch (Exception ex)
                {
                    throw new FlowException(step, ex.Message, ex);
                }
            }
        }

        /// <summary>
        /// Evaluates an expression with the current variables.
        /// <para>現在の変数で式を評価する。</para>
        /// </summary>
        public object Eval(string expression)
        {
            return Expr.Evaluate(expression, _vars);
        }

        /// <summary>
        /// Replaces the %expression% parts of a text using the current variables.
        /// <para>現在の変数を使って文字列の %式% 部分を置き換える。</para>
        /// </summary>
        public string Interpolate(string text)
        {
            return Expr.Interpolate(text, _vars);
        }

        /// <summary>
        /// Creates or overwrites a variable; throws if the name is invalid.
        /// <para>変数を作成または上書きする。名前が無効なら例外を投げる。</para>
        /// </summary>
        public void SetVariable(string name, object value)
        {
            string err;
            if (!IsValidName(name, out err)) throw new InvalidOperationException(err);
            if (value is int i) value = (double)i;
            lock (_varLock) _vars[name] = value;
        }

        /// <summary>
        /// Thread-safe copy of the variables, for display.
        /// <para>表示用の、スレッドセーフな変数のコピー。</para>
        /// </summary>
        public List<KeyValuePair<string, object>> SnapshotVariables()
        {
            lock (_varLock) return _vars.OrderBy(kv => kv.Key, StringComparer.OrdinalIgnoreCase).ToList();
        }

        /// <summary>
        /// Writes a line to the output, if a Log callback is set.
        /// <para>Log コールバックが設定されていれば、出力に 1 行書き込む。</para>
        /// </summary>
        public void WriteLog(string text)
        {
            var log = Log;
            if (log != null) log(text);
        }
    }
}
