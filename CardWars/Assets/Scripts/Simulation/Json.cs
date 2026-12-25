using System.Collections.Generic;
namespace CardWars
{

/// <summary>Minimal JSON parser (objects, arrays, strings, ints, null). Sufficient for the card/deck data files.</summary>
public static class Json
{
    public static object Parse(string text)
    {
        int pos = 0;
        SkipWs(text, ref pos);
        object value = ParseValue(text, ref pos);
        SkipWs(text, ref pos);
        if (pos != text.Length) throw new System.Exception("Unexpected trailing JSON content");
        return value;
    }

    private static void SkipWs(string t, ref int p)
    {
        while (p < t.Length && char.IsWhiteSpace(t[p])) p++;
    }

    private static object ParseValue(string t, ref int p)
    {
        SkipWs(t, ref p);
        if (p >= t.Length) throw new System.Exception("Unexpected end of JSON");
        char c = t[p];
        if (c == '{') return ParseObject(t, ref p);
        if (c == '[') return ParseArray(t, ref p);
        if (c == '"') return ParseString(t, ref p);
        if (c == 'n') { p += 4; return null; }
        int start = p;
        while (p < t.Length && (char.IsDigit(t[p]) || t[p] == '-' || t[p] == '+' || t[p] == '.' || t[p] == 'e' || t[p] == 'E')) p++;
        if (p == start) throw new System.Exception("Invalid JSON value");
        string num = t.Substring(start, p - start);
        if (num.IndexOf('.') >= 0 || num.IndexOf('e') >= 0 || num.IndexOf('E') >= 0) return double.Parse(num);
        return int.Parse(num);
    }

    private static Dictionary<string, object> ParseObject(string t, ref int p)
    {
        var dict = new Dictionary<string, object>();
        p++; // consume '{'
        SkipWs(t, ref p);
        if (p < t.Length && t[p] == '}') { p++; return dict; }
        while (true)
        {
            SkipWs(t, ref p);
            if (p >= t.Length || t[p] != '"') throw new System.Exception("Expected string key");
            string key = ParseString(t, ref p);
            SkipWs(t, ref p);
            if (p >= t.Length || t[p] != ':') throw new System.Exception("Expected ':'");
            p++;
            object value = ParseValue(t, ref p);
            dict[key] = value;
            SkipWs(t, ref p);
            if (p >= t.Length) throw new System.Exception("Unterminated object");
            if (t[p] == ',') { p++; continue; }
            if (t[p] == '}') { p++; break; }
            throw new System.Exception("Expected ',' or '}'");
        }
        return dict;
    }

    private static List<object> ParseArray(string t, ref int p)
    {
        var list = new List<object>();
        p++; // consume '['
        SkipWs(t, ref p);
        if (p < t.Length && t[p] == ']') { p++; return list; }
        while (true)
        {
            object value = ParseValue(t, ref p);
            list.Add(value);
            SkipWs(t, ref p);
            if (p >= t.Length) throw new System.Exception("Unterminated array");
            if (t[p] == ',') { p++; continue; }
            if (t[p] == ']') { p++; break; }
            throw new System.Exception("Expected ',' or ']'");
        }
        return list;
    }

    private static string ParseString(string t, ref int p)
    {
        p++; // consume opening quote
        var sb = new System.Text.StringBuilder();
        while (true)
        {
            if (p >= t.Length) throw new System.Exception("Unterminated string");
            char c = t[p];
            if (c == '"') { p++; break; }
            if (c == '\\') { p++; if (p >= t.Length) throw new System.Exception("Bad escape"); sb.Append(t[p]); }
            else sb.Append(c);
            p++;
        }
        return sb.ToString();
    }
}
}
