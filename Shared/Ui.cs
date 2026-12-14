using UnityEngine;
namespace RedLife.Shared;
internal static class Ui
{
    internal static bool Ctrl => Input.GetKey(KeyCode.LeftControl) || Input.GetKey(KeyCode.RightControl);
    internal static bool Press(KeyCode key) => Ctrl && Input.GetKeyDown(key);
    internal static bool Russian(string language) => string.Equals(language,"ru", StringComparison.OrdinalIgnoreCase) ||
        (string.Equals(language,"auto", StringComparison.OrdinalIgnoreCase) && Application.systemLanguage == SystemLanguage.Russian);
    internal static string T(string language, string ru, string en) => Russian(language) ? ru : en;
    internal static float Width(float desired) => Math.Max(1, Math.Min(desired, Screen.width - 24));
    internal static void Line(float x, ref float y, float width, string text, Color? color = null)
    {
        var old = GUI.contentColor;
        try { if (color.HasValue) GUI.contentColor = color.Value; GUI.Label(new Rect(x, y, width, 22), text); }
        finally { GUI.contentColor = old; }
        y += 22;
    }
    internal static string Num(float n) => float.IsFinite(n) ? n.ToString("0.##", System.Globalization.CultureInfo.InvariantCulture) : "N/A";
}
