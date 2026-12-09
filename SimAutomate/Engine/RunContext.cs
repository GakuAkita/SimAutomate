using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using System.Threading;
using SimAutomate.Localization;
using SimAutomate.Model;

namespace SimAutomate.Engine
{
    /// <summary>A step failed while running. Carries the step so the UI can point at it.</summary>
    public class FlowException : Exception
    {
        public Step Step { get; private set; }
        /// <summary>Wraps the original error together with the step that caused it.</summary>
        public FlowException(Step step, string message, Exception inner) : base(message, inner) { Step = step; }
    }

    /// <summary>Thrown by Break / Continue steps and caught by the enclosing loop.</summary>
    public abstract class LoopSignal : Exception { }
    public sealed class BreakSignal : LoopSignal { }
    public sealed class ContinueSignal : LoopSignal { }

    /// <summary>Holds the state of one run: variables, cancellation, callbacks to the UI.</summary>
    public class RunContext
    {
        private static readonly Regex NameRegex = new Regex(@"^[\p{L}_][\p{L}\p{Nd}_]*$");
        private static readonly string[] Reserved = { "true", "false", "and", "or", "not" };

        private readonly Dictionary<string, object> _vars = new Dictionary<string, object>(StringComparer.OrdinalIgnoreCase);
        private readonly object _varLock = new object();
        private volatile Step _current;
        private volatile int _stepDelayMs;

        /// <summary>Creates the state for one run; the token is used to stop it.</summary>
        public RunContext(CancellationToken token) { Token = token; }

        public CancellationToken Token { get; private set; }
        public Step CurrentStep { get { return _current; } }
        public int StepDelayMs { get { return _stepDelayMs; } set { _stepDelayMs = value; } }
        public int LoopDepth { get; set; }

        /// <summary>Called (on the worker thread) to write a line to the output.</summary>
        public Action<string> Log { get; set; }

        /// <summary>Called (on the worker thread) to show a message box; must marshal to the UI.</summary>
        public Action<string, string> ShowMessage { get; set; }

        /// <summary>Checks a variable name. If it is invalid, error holds the translated reason.</summary>
        public static bool IsValidName(string name, out string error)
        {
            error = null;
            if (string.IsNullOrWhiteSpace(name)) error = L.T("Err_NameRequired");
            else if (!NameRegex.IsMatch(name)) error = L.F("Err_NameInvalid", name);
            else if (Reserved.Contains(name, StringComparer.OrdinalIgnoreCase)) error = L.F("Err_NameReserved", name);
            return error == null;
        }

        /// <summary>Runs the enabled steps in order, with the step delay before each. Errors are rethrown as FlowException.</summary>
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

        /// <summary>Evaluates an expression with the current variables.</summary>
        public object Eval(string expression)
        {
            return Expr.Evaluate(expression, _vars);
        }

        /// <summary>Replaces the %expression% parts of a text using the current variables.</summary>
        public string Interpolate(string text)
        {
            return Expr.Interpolate(text, _vars);
        }

        /// <summary>Creates or overwrites a variable; throws if the name is invalid.</summary>
        public void SetVariable(string name, object value)
        {
            string err;
            if (!IsValidName(name, out err)) throw new InvalidOperationException(err);
            if (value is int i) value = (double)i;
            lock (_varLock) _vars[name] = value;
        }

        /// <summary>Thread-safe copy of the variables, for display.</summary>
        public List<KeyValuePair<string, object>> SnapshotVariables()
        {
            lock (_varLock) return _vars.OrderBy(kv => kv.Key, StringComparer.OrdinalIgnoreCase).ToList();
        }

        /// <summary>Writes a line to the output, if a Log callback is set.</summary>
        public void WriteLog(string text)
        {
            var log = Log;
            if (log != null) log(text);
        }
    }
}
