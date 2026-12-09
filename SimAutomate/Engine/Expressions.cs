using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using SimAutomate.Localization;

namespace SimAutomate.Engine
{
    /// <summary>Error raised while parsing or evaluating an expression.</summary>
    public class ExpressionException : Exception
    {
        /// <summary>Creates the error with a message that is shown to the user.</summary>
        public ExpressionException(string message) : base(message) { }
    }

    /// <summary>A compiled expression: evaluates against a variable table.</summary>
    public delegate object CompiledExpr(IDictionary<string, object> vars);

    /// <summary>
    /// Value helpers. Runtime values are always one of: double, string, bool.
    /// </summary>
    public static class Values
    {
        public static readonly CultureInfo Inv = CultureInfo.InvariantCulture;

        /// <summary>Converts a number or numeric text to double. Returns false for anything else, including booleans.</summary>
        public static bool TryNumber(object v, out double d)
        {
            if (v is double x) { d = x; return true; }
            if (v is int i) { d = i; return true; }
            var s = v as string;
            if (s != null && s.Trim().Length > 0 &&
                double.TryParse(s.Trim(), NumberStyles.Float, Inv, out d)) return true;
            d = 0;
            return false;
        }

        /// <summary>Converts a value to a number (true = 1, false and null = 0); throws if it is not numeric.</summary>
        public static double ToNumber(object v)
        {
            double d;
            if (TryNumber(v, out d)) return d;
            if (v is bool b) return b ? 1 : 0;
            if (v == null) return 0;
            throw new ExpressionException(L.F("Err_NotANumber", ToText(v)));
        }

        /// <summary>Converts a value to a boolean. False values are 0, empty text, "0", "false" and null.</summary>
        public static bool ToBool(object v)
        {
            if (v is bool b) return b;
            if (v is double d) return d != 0;
            var s = v as string;
            if (s != null)
                return s.Length > 0 && s != "0" && !s.Equals("false", StringComparison.OrdinalIgnoreCase);
            return v != null;
        }

        /// <summary>Converts a value to text, independent of the Windows regional settings.</summary>
        public static string ToText(object v)
        {
            if (v == null) return "";
            if (v is double d) return d.ToString(Inv);
            if (v is bool b) return b ? "true" : "false";
            return Convert.ToString(v, Inv);
        }

        /// <summary>Translated name of a value's type, for the variables list.</summary>
        public static string TypeName(object v)
        {
            if (v is double) return L.T("Type_Number");
            if (v is bool) return L.T("Type_Boolean");
            if (v is string) return L.T("Type_Text");
            return v == null ? "(none)" : v.GetType().Name;
        }

        /// <summary>The + operator: joins text if either side is text, otherwise adds numbers.</summary>
        public static object Add(object a, object b)
        {
            if (a is string || b is string) return ToText(a) + ToText(b);
            return ToNumber(a) + ToNumber(b);
        }

        /// <summary>The == operator: compares as booleans, then as numbers, otherwise as case-sensitive text.</summary>
        public static bool AreEqual(object a, object b)
        {
            if (a is bool || b is bool) return ToBool(a) == ToBool(b);
            double x, y;
            if (TryNumber(a, out x) && TryNumber(b, out y)) return x == y;
            return string.Equals(ToText(a), ToText(b), StringComparison.Ordinal);
        }

        /// <summary>Ordering for the relational operators: numeric if both sides are numbers, otherwise by text.</summary>
        public static int Compare(object a, object b)
        {
            double x, y;
            if (TryNumber(a, out x) && TryNumber(b, out y)) return x.CompareTo(y);
            return string.Compare(ToText(a), ToText(b), StringComparison.Ordinal);
        }
    }

    /// <summary>
    /// Small expression language:
    ///   literals   : 12, 3.5, "text", 'text', true, false
    ///   variables  : myVar   (letters, digits, underscore)
    ///   operators  : + - * / %   == != &lt;&gt; &lt; &lt;= &gt; &gt;=   &amp;&amp; || !   and or not   ( )
    ///   functions  : len upper lower trim contains replace substr str num int round floor ceil abs min max rand now
    /// </summary>
    public static class Expr
    {
        private static readonly ConcurrentDictionary<string, CompiledExpr> Cache =
            new ConcurrentDictionary<string, CompiledExpr>();

        /// <summary>Parses an expression, or returns the cached result. Throws ExpressionException on a syntax error.</summary>
        public static CompiledExpr Compile(string text)
        {
            if (string.IsNullOrWhiteSpace(text)) throw new ExpressionException(L.T("Err_Empty"));
            return Cache.GetOrAdd(text, t => new Parser(t).ParseAll());
        }

        /// <summary>Compiles and evaluates an expression with the given variables.</summary>
        public static object Evaluate(string text, IDictionary<string, object> vars)
        {
            return Compile(text)(vars);
        }

        /// <summary>Replaces %expression% segments in text. Use %% for a literal percent sign.</summary>
        public static string Interpolate(string text, IDictionary<string, object> vars)
        {
            var sb = new StringBuilder();
            foreach (var part in Split(text))
                sb.Append(part.IsExpr ? Values.ToText(Evaluate(part.Text, vars)) : part.Text);
            return sb.ToString();
        }

        /// <summary>The %...% expressions inside a text, for validation.</summary>
        public static IEnumerable<string> EmbeddedExpressions(string text)
        {
            return Split(text).Where(p => p.IsExpr).Select(p => p.Text);
        }

        private struct Part { public bool IsExpr; public string Text; }

        /// <summary>Splits a text into literal parts and %expression% parts. An unclosed % is kept as literal text.</summary>
        private static List<Part> Split(string text)
        {
            var parts = new List<Part>();
            if (string.IsNullOrEmpty(text)) return parts;
            var lit = new StringBuilder();
            int i = 0;
            while (i < text.Length)
            {
                char c = text[i];
                if (c != '%') { lit.Append(c); i++; continue; }
                if (i + 1 < text.Length && text[i + 1] == '%') { lit.Append('%'); i += 2; continue; }
                int end = text.IndexOf('%', i + 1);
                if (end < 0) { lit.Append(text, i, text.Length - i); break; }
                if (lit.Length > 0) { parts.Add(new Part { Text = lit.ToString() }); lit.Clear(); }
                parts.Add(new Part { IsExpr = true, Text = text.Substring(i + 1, end - i - 1) });
                i = end + 1;
            }
            if (lit.Length > 0) parts.Add(new Part { Text = lit.ToString() });
            return parts;
        }

        // ------------------------------------------------------------------ functions

        private class Func
        {
            public int Min, Max;
            public Func<object[], object> Body;
            /// <summary>Defines a function by its minimum and maximum argument count and its implementation.</summary>
            public Func(int min, int max, Func<object[], object> body) { Min = min; Max = max; Body = body; }
        }

        private static readonly Random Rng = new Random();

        private static readonly Dictionary<string, Func> Functions =
            new Dictionary<string, Func>(StringComparer.OrdinalIgnoreCase)
            {
                { "len",      new Func(1, 1, a => (double)Values.ToText(a[0]).Length) },
                { "upper",    new Func(1, 1, a => Values.ToText(a[0]).ToUpperInvariant()) },
                { "lower",    new Func(1, 1, a => Values.ToText(a[0]).ToLowerInvariant()) },
                { "trim",     new Func(1, 1, a => Values.ToText(a[0]).Trim()) },
                { "contains", new Func(2, 2, a => Values.ToText(a[0]).Contains(Values.ToText(a[1]))) },
                { "replace",  new Func(3, 3, a => Values.ToText(a[0]).Replace(Values.ToText(a[1]), Values.ToText(a[2]))) },
                { "substr",   new Func(2, 3, Substr) },
                { "str",      new Func(1, 1, a => Values.ToText(a[0])) },
                { "num",      new Func(1, 1, a => Values.ToNumber(a[0])) },
                { "int",      new Func(1, 1, a => Math.Truncate(Values.ToNumber(a[0]))) },
                { "round",    new Func(1, 2, a => Math.Round(Values.ToNumber(a[0]),
                                  a.Length > 1 ? (int)Values.ToNumber(a[1]) : 0, MidpointRounding.AwayFromZero)) },
                { "floor",    new Func(1, 1, a => Math.Floor(Values.ToNumber(a[0]))) },
                { "ceil",     new Func(1, 1, a => Math.Ceiling(Values.ToNumber(a[0]))) },
                { "abs",      new Func(1, 1, a => Math.Abs(Values.ToNumber(a[0]))) },
                { "min",      new Func(1, int.MaxValue, a => a.Select(Values.ToNumber).Min()) },
                { "max",      new Func(1, int.MaxValue, a => a.Select(Values.ToNumber).Max()) },
                { "rand",     new Func(2, 2, RandomInt) },
                { "now",      new Func(0, 0, a => DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss", Values.Inv)) },
            };

        public static IEnumerable<string> FunctionNames { get { return Functions.Keys; } }

        /// <summary>substr(text, start [, length]): start is zero-based; out-of-range values are clamped.</summary>
        private static object Substr(object[] a)
        {
            string s = Values.ToText(a[0]);
            int start = Math.Max(0, Math.Min(s.Length, (int)Values.ToNumber(a[1])));
            int len = a.Length > 2 ? (int)Values.ToNumber(a[2]) : s.Length - start;
            len = Math.Max(0, Math.Min(len, s.Length - start));
            return s.Substring(start, len);
        }

        /// <summary>rand(a, b): random whole number between a and b, both included.</summary>
        private static object RandomInt(object[] a)
        {
            int lo = (int)Values.ToNumber(a[0]), hi = (int)Values.ToNumber(a[1]);
            if (hi < lo) { int t = lo; lo = hi; hi = t; }
            lock (Rng) return (double)Rng.Next(lo, hi + 1);
        }

        // ------------------------------------------------------------------ parser

        private enum Kind { Number, String, Ident, Op, End }

        private sealed class Parser
        {
            private readonly string _s;
            private int _pos;
            private Kind _kind;
            private string _text;
            private object _value;
            private int _tokStart;

            /// <summary>Starts parsing the text by reading its first token.</summary>
            public Parser(string s) { _s = s; Next(); }

            /// <summary>Creates an error that includes the position of the current token.</summary>
            private ExpressionException Error(string msg)
            {
                return new ExpressionException(L.F("Err_AtPosition", msg, _tokStart + 1, _s));
            }

            /// <summary>Reads the next token (number, text, name or operator) into the current-token fields.</summary>
            private void Next()
            {
                while (_pos < _s.Length && char.IsWhiteSpace(_s[_pos])) _pos++;
                _tokStart = _pos;
                _value = null;
                if (_pos >= _s.Length) { _kind = Kind.End; _text = L.T("Err_EndOfExpression"); return; }

                char c = _s[_pos];
                if (char.IsDigit(c) || (c == '.' && _pos + 1 < _s.Length && char.IsDigit(_s[_pos + 1])))
                {
                    while (_pos < _s.Length && (char.IsDigit(_s[_pos]) || _s[_pos] == '.')) _pos++;
                    _text = _s.Substring(_tokStart, _pos - _tokStart);
                    double d;
                    if (!double.TryParse(_text, NumberStyles.Float, Values.Inv, out d)) throw Error(L.F("Err_InvalidNumber", _text));
                    _kind = Kind.Number; _value = d;
                    return;
                }
                if (c == '"' || c == '\'')
                {
                    var sb = new StringBuilder();
                    _pos++;
                    while (true)
                    {
                        if (_pos >= _s.Length) throw Error(L.F("Err_UnclosedText", c));
                        char ch = _s[_pos++];
                        if (ch == c) break;
                        if (ch == '\\' && _pos < _s.Length)
                        {
                            char e = _s[_pos++];
                            sb.Append(e == 'n' ? '\n' : e == 't' ? '\t' : e);
                        }
                        else sb.Append(ch);
                    }
                    _kind = Kind.String; _value = sb.ToString(); _text = "\"" + _value + "\"";
                    return;
                }
                if (char.IsLetter(c) || c == '_')
                {
                    while (_pos < _s.Length && (char.IsLetterOrDigit(_s[_pos]) || _s[_pos] == '_')) _pos++;
                    _kind = Kind.Ident; _text = _s.Substring(_tokStart, _pos - _tokStart);
                    return;
                }
                if (_pos + 1 < _s.Length)
                {
                    string two = _s.Substring(_pos, 2);
                    if (two == "&&" || two == "||" || two == "==" || two == "!=" || two == "<>" || two == "<=" || two == ">=")
                    {
                        _pos += 2; _kind = Kind.Op; _text = two;
                        return;
                    }
                }
                if ("+-*/%!<>=(),".IndexOf(c) >= 0)
                {
                    _pos++; _kind = Kind.Op; _text = c.ToString();
                    return;
                }
                throw Error(L.F("Err_UnexpectedChar", c));
            }

            /// <summary>True if the current token is the given operator.</summary>
            private bool IsOp(string op) { return _kind == Kind.Op && _text == op; }
            /// <summary>True if the current token is the given word, ignoring case.</summary>
            private bool IsWord(string w) { return _kind == Kind.Ident && string.Equals(_text, w, StringComparison.OrdinalIgnoreCase); }

            /// <summary>Skips the given operator, or throws if the current token is something else.</summary>
            private void Expect(string op)
            {
                if (!IsOp(op)) throw Error(L.F("Err_Expected", op, _text));
                Next();
            }

            /// <summary>Parses the whole text; anything left over is an error.</summary>
            public CompiledExpr ParseAll()
            {
                var e = ParseOr();
                if (_kind != Kind.End) throw Error(L.F("Err_Unexpected", _text));
                return e;
            }

            /// <summary>Parses || / or (lowest precedence). The right side is only evaluated if needed.</summary>
            private CompiledExpr ParseOr()
            {
                var left = ParseAnd();
                while (IsOp("||") || IsWord("or"))
                {
                    Next();
                    var a = left; var b = ParseAnd();
                    left = v => Values.ToBool(a(v)) || Values.ToBool(b(v));
                }
                return left;
            }

            /// <summary>Parses the logical "and" operators. The right side is only evaluated if needed.</summary>
            private CompiledExpr ParseAnd()
            {
                var left = ParseEquality();
                while (IsOp("&&") || IsWord("and"))
                {
                    Next();
                    var a = left; var b = ParseEquality();
                    left = v => Values.ToBool(a(v)) && Values.ToBool(b(v));
                }
                return left;
            }

            /// <summary>Parses the equal / not equal operators. A single = also means "equal".</summary>
            private CompiledExpr ParseEquality()
            {
                var left = ParseComparison();
                while (IsOp("==") || IsOp("=") || IsOp("!=") || IsOp("<>"))
                {
                    bool neg = IsOp("!=") || IsOp("<>");
                    Next();
                    var a = left; var b = ParseComparison();
                    left = v => Values.AreEqual(a(v), b(v)) != neg;
                }
                return left;
            }

            /// <summary>Parses the less than / greater than operators.</summary>
            private CompiledExpr ParseComparison()
            {
                var left = ParseAdditive();
                while (IsOp("<") || IsOp("<=") || IsOp(">") || IsOp(">="))
                {
                    string op = _text;
                    Next();
                    var a = left; var b = ParseAdditive();
                    switch (op)
                    {
                        case "<": left = v => Values.Compare(a(v), b(v)) < 0; break;
                        case "<=": left = v => Values.Compare(a(v), b(v)) <= 0; break;
                        case ">": left = v => Values.Compare(a(v), b(v)) > 0; break;
                        default: left = v => Values.Compare(a(v), b(v)) >= 0; break;
                    }
                }
                return left;
            }

            /// <summary>Parses + and -.</summary>
            private CompiledExpr ParseAdditive()
            {
                var left = ParseMultiplicative();
                while (IsOp("+") || IsOp("-"))
                {
                    bool plus = IsOp("+");
                    Next();
                    var a = left; var b = ParseMultiplicative();
                    if (plus) left = v => Values.Add(a(v), b(v));
                    else left = v => Values.ToNumber(a(v)) - Values.ToNumber(b(v));
                }
                return left;
            }

            /// <summary>Parses *, / and %. Dividing by zero is an error when evaluated.</summary>
            private CompiledExpr ParseMultiplicative()
            {
                var left = ParseUnary();
                while (IsOp("*") || IsOp("/") || IsOp("%"))
                {
                    string op = _text;
                    Next();
                    var a = left; var b = ParseUnary();
                    if (op == "*") left = v => Values.ToNumber(a(v)) * Values.ToNumber(b(v));
                    else
                    {
                        bool div = op == "/";
                        left = v =>
                        {
                            double x = Values.ToNumber(a(v)), y = Values.ToNumber(b(v));
                            if (y == 0) throw new ExpressionException(L.T("Err_DivByZero"));
                            return div ? x / y : x % y;
                        };
                    }
                }
                return left;
            }

            /// <summary>Parses a leading -, +, ! or not.</summary>
            private CompiledExpr ParseUnary()
            {
                if (IsOp("-")) { Next(); var a = ParseUnary(); return v => -Values.ToNumber(a(v)); }
                if (IsOp("+")) { Next(); var a = ParseUnary(); return v => Values.ToNumber(a(v)); }
                if (IsOp("!") || IsWord("not")) { Next(); var a = ParseUnary(); return v => !Values.ToBool(a(v)); }
                return ParsePrimary();
            }

            /// <summary>Parses a literal, a variable, a function call or an expression in parentheses.</summary>
            private CompiledExpr ParsePrimary()
            {
                if (_kind == Kind.Number || _kind == Kind.String)
                {
                    object val = _value;
                    Next();
                    return v => val;
                }
                if (IsOp("("))
                {
                    Next();
                    var e = ParseOr();
                    Expect(")");
                    return e;
                }
                if (_kind == Kind.Ident)
                {
                    string name = _text;
                    if (IsWord("true")) { Next(); return v => true; }
                    if (IsWord("false")) { Next(); return v => false; }
                    Next();
                    if (IsOp("(")) return ParseCall(name);
                    return v =>
                    {
                        object val;
                        if (v != null && v.TryGetValue(name, out val)) return val;
                        throw new ExpressionException(L.F("Err_UndefinedVariable", name));
                    };
                }
                throw Error(_kind == Kind.End ? L.T("Err_Incomplete") : L.F("Err_Unexpected", _text));
            }

            /// <summary>Parses the arguments of a function call and checks their count.</summary>
            private CompiledExpr ParseCall(string name)
            {
                Func f;
                if (!Functions.TryGetValue(name, out f)) throw Error(L.F("Err_UnknownFunction", name));
                Next(); // (
                var args = new List<CompiledExpr>();
                if (!IsOp(")"))
                {
                    args.Add(ParseOr());
                    while (IsOp(",")) { Next(); args.Add(ParseOr()); }
                }
                Expect(")");
                if (args.Count < f.Min || args.Count > f.Max)
                    throw Error(L.F("Err_ArgCount", name,
                        f.Min == f.Max ? f.Min.ToString() :
                        f.Max == int.MaxValue ? L.F("Err_ArgsAtLeast", f.Min) : L.F("Err_ArgsRange", f.Min, f.Max)));
                var arr = args.ToArray();
                return v => f.Body(arr.Select(a => a(v)).ToArray());
            }
        }
    }
}
