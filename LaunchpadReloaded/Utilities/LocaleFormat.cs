using MiraAPI.Translation;

namespace LaunchpadRevamped.Utilities;

/// <summary>
/// Fills in the {placeholders} of a translated text. The new roles use this instead of MiraLocaleManager.GetParsed so they do not
/// depend on which form of GetParsed the installed MiraAPI offers (it only needs MiraLocaleManager.Get).
/// </summary>
public static class LocaleFormat
{
    public static string Parsed(string key, params (string Name, string Value)[] replacements)
    {
        var text = MiraLocaleManager.Get(key);
        foreach (var (name, value) in replacements)
        {
            text = text.Replace(name, value);
        }

        return text;
    }
}
