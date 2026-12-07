using System;
using System.Collections.Generic;
using System.Globalization;
using System.Reflection;

namespace Entities.Helpers
{
    /// <summary>
    /// Safe recursive-descent arithmetic formula evaluator and model applier.
    /// Supports +, -, *, /, %, parentheses, numeric literals, model property identifiers,
    /// and functions: ROUND, ABS, MIN, MAX, FLOOR, CEIL, CEILING.
    /// </summary>
    public static class FormulaEvaluator
    {
        public static decimal EvaluateDecimal(string formulaExpr, object model, int? scale = null)
        {
            if (string.IsNullOrWhiteSpace(formulaExpr))
                throw new ArgumentException("Formula expression cannot be empty.", nameof(formulaExpr));
            if (model == null)
                throw new ArgumentNullException(nameof(model));

            var lookup = BuildPropertyLookup(model);
            var parser = new Parser(formulaExpr, lookup);
            decimal value = parser.ParseExpression();
            parser.EnsureEnd();

            if (scale.HasValue && scale.Value >= 0)
            {
                value = Math.Round(value, Math.Min(scale.Value, 28), MidpointRounding.AwayFromZero);
            }

            return value;
        }

        public static void ApplyToModel<T>(T model, string targetPropertyName, string formulaExpr, int? scale = null)
        {
            if (model == null || string.IsNullOrWhiteSpace(targetPropertyName) || string.IsNullOrWhiteSpace(formulaExpr))
                return;

            var prop = typeof(T).GetProperty(
                targetPropertyName,
                BindingFlags.Public | BindingFlags.Instance | BindingFlags.IgnoreCase);

            if (prop == null || !prop.CanWrite)
                return;

            decimal computed = EvaluateDecimal(formulaExpr, model, scale);
            var targetType = Nullable.GetUnderlyingType(prop.PropertyType) ?? prop.PropertyType;

            object? converted;
            if (targetType == typeof(decimal))
                converted = computed;
            else if (targetType == typeof(double))
                converted = (double)computed;
            else if (targetType == typeof(float))
                converted = (float)computed;
            else if (targetType == typeof(int))
                converted = (int)Math.Round(computed, 0, MidpointRounding.AwayFromZero);
            else if (targetType == typeof(long))
                converted = (long)Math.Round(computed, 0, MidpointRounding.AwayFromZero);
            else if (targetType == typeof(short))
                converted = (short)Math.Round(computed, 0, MidpointRounding.AwayFromZero);
            else if (targetType == typeof(byte))
                converted = (byte)Math.Round(computed, 0, MidpointRounding.AwayFromZero);
            else if (targetType == typeof(string))
                converted = computed.ToString(CultureInfo.InvariantCulture);
            else
                converted = Convert.ChangeType(computed, targetType, CultureInfo.InvariantCulture);

            prop.SetValue(model, converted);
        }

        private static Dictionary<string, decimal> BuildPropertyLookup(object model)
        {
            var dict = new Dictionary<string, decimal>(StringComparer.OrdinalIgnoreCase);
            if (model is IDictionary<string, object?> map)
            {
                foreach (var kv in map)
                {
                    dict[kv.Key] = ToDecimal(kv.Value);
                }
                return dict;
            }

            foreach (var prop in model.GetType().GetProperties(BindingFlags.Public | BindingFlags.Instance))
            {
                if (!prop.CanRead || prop.GetIndexParameters().Length > 0)
                    continue;
                dict[prop.Name] = ToDecimal(prop.GetValue(model));
            }
            return dict;
        }

        private static decimal ToDecimal(object? val)
        {
            if (val == null || val is DBNull)
                return 0m;
            if (val is decimal d)
                return d;
            if (val is bool b)
                return b ? 1m : 0m;
            if (val is string s)
            {
                return decimal.TryParse(s.Trim(), NumberStyles.Any, CultureInfo.InvariantCulture, out var parsed)
                    ? parsed
                    : 0m;
            }
            try
            {
                return Convert.ToDecimal(val, CultureInfo.InvariantCulture);
            }
            catch
            {
                return 0m;
            }
        }

        private sealed class Parser
        {
            private readonly string _text;
            private readonly Dictionary<string, decimal> _vars;
            private int _pos;

            public Parser(string text, Dictionary<string, decimal> vars)
            {
                _text = text;
                _vars = vars;
            }

            public void EnsureEnd()
            {
                SkipWhitespace();
                if (_pos < _text.Length)
                    throw new FormatException($"Unexpected token '{_text[_pos]}' at position {_pos} in formula '{_text}'.");
            }

            public decimal ParseExpression()
            {
                decimal left = ParseTerm();
                while (true)
                {
                    SkipWhitespace();
                    if (_pos >= _text.Length) break;
                    char op = _text[_pos];
                    if (op != '+' && op != '-') break;
                    _pos++;
                    decimal right = ParseTerm();
                    left = op == '+' ? left + right : left - right;
                }
                return left;
            }

            private decimal ParseTerm()
            {
                decimal left = ParseUnary();
                while (true)
                {
                    SkipWhitespace();
                    if (_pos >= _text.Length) break;
                    char op = _text[_pos];
                    if (op != '*' && op != '/' && op != '%') break;
                    _pos++;
                    decimal right = ParseUnary();
                    if (op == '*') left *= right;
                    else if (op == '/') left = right == 0m ? 0m : left / right;
                    else left = right == 0m ? 0m : left % right;
                }
                return left;
            }

            private decimal ParseUnary()
            {
                SkipWhitespace();
                if (_pos < _text.Length)
                {
                    if (_text[_pos] == '+') { _pos++; return ParseUnary(); }
                    if (_text[_pos] == '-') { _pos++; return -ParseUnary(); }
                }
                return ParsePrimary();
            }

            private decimal ParsePrimary()
            {
                SkipWhitespace();
                if (_pos >= _text.Length)
                    throw new FormatException($"Unexpected end of formula '{_text}'.");

                char c = _text[_pos];
                if (c == '(')
                {
                    _pos++;
                    decimal inner = ParseExpression();
                    SkipWhitespace();
                    if (_pos >= _text.Length || _text[_pos] != ')')
                        throw new FormatException($"Missing closing ')' at position {_pos} in formula '{_text}'.");
                    _pos++;
                    return inner;
                }

                if (char.IsDigit(c) || c == '.')
                {
                    int start = _pos;
                    bool hasDot = false;
                    while (_pos < _text.Length && (char.IsDigit(_text[_pos]) || (!hasDot && _text[_pos] == '.')))
                    {
                        if (_text[_pos] == '.') hasDot = true;
                        _pos++;
                    }
                    string numStr = _text.Substring(start, _pos - start);
                    return decimal.Parse(numStr, NumberStyles.Any, CultureInfo.InvariantCulture);
                }

                if (char.IsLetter(c) || c == '_')
                {
                    int start = _pos;
                    while (_pos < _text.Length && (char.IsLetterOrDigit(_text[_pos]) || _text[_pos] == '_'))
                        _pos++;

                    string ident = _text.Substring(start, _pos - start);
                    SkipWhitespace();

                    if (_pos < _text.Length && _text[_pos] == '(')
                    {
                        _pos++;
                        var args = new List<decimal>();
                        SkipWhitespace();
                        if (_pos < _text.Length && _text[_pos] != ')')
                        {
                            while (true)
                            {
                                args.Add(ParseExpression());
                                SkipWhitespace();
                                if (_pos < _text.Length && _text[_pos] == ',')
                                {
                                    _pos++;
                                    continue;
                                }
                                break;
                            }
                        }
                        if (_pos >= _text.Length || _text[_pos] != ')')
                            throw new FormatException($"Missing closing ')' for function '{ident}' in formula '{_text}'.");
                        _pos++;
                        return InvokeFunction(ident, args);
                    }

                    return _vars.TryGetValue(ident, out var val) ? val : 0m;
                }

                throw new FormatException($"Invalid character '{c}' at position {_pos} in formula '{_text}'.");
            }

            private static decimal InvokeFunction(string name, List<decimal> args)
            {
                if (args.Count == 0)
                    return 0m;

                switch (name.ToUpperInvariant())
                {
                    case "ABS":
                        return Math.Abs(args[0]);
                    case "FLOOR":
                        return Math.Floor(args[0]);
                    case "CEIL":
                    case "CEILING":
                        return Math.Ceiling(args[0]);
                    case "ROUND":
                        int digits = args.Count > 1 ? Math.Clamp((int)args[1], 0, 28) : 0;
                        return Math.Round(args[0], digits, MidpointRounding.AwayFromZero);
                    case "MIN":
                        decimal min = args[0];
                        for (int i = 1; i < args.Count; i++)
                            if (args[i] < min) min = args[i];
                        return min;
                    case "MAX":
                        decimal max = args[0];
                        for (int i = 1; i < args.Count; i++)
                            if (args[i] > max) max = args[i];
                        return max;
                    default:
                        throw new FormatException($"Unsupported formula function '{name}'.");
                }
            }

            private void SkipWhitespace()
            {
                while (_pos < _text.Length && char.IsWhiteSpace(_text[_pos]))
                    _pos++;
            }
        }
    }
}
