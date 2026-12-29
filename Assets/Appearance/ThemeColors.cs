using System.Collections.Generic;

namespace SteelsFab.Appearance
{
    internal readonly struct ThemeColors(bool dark)
    {
        internal uint Window => dark ? 0x151A23u : 0xF0F3F7u;
        internal uint Surface => dark ? 0x1C2430u : 0xFFFFFFu;
        internal uint Raised => dark ? 0x263140u : 0xF4F6FAu;
        internal uint Input => dark ? 0x141B26u : 0xFFFFFFu;
        internal uint Text => dark ? 0xE8EEF7u : 0x182334u;
        internal uint Muted => dark ? 0xA9B8CCu : 0x475971u;
        internal uint Disabled => dark ? 0x8899AFu : 0x66768Bu;
        internal uint Border => dark ? 0x3E4D61u : 0xCCD5E1u;
        internal uint Hover => dark ? 0x304662u : 0xE6EFFAu;
        internal uint Selected => dark ? 0x314E72u : 0xD7E7FCu;
        internal uint Accent => dark ? 0x8CC1FFu : 0x175CB2u;
        internal static uint AccentFill => 0x2454B9u;
        internal static uint OnAccent => 0xFFFFFFu;
        internal uint Canvas => dark ? 0x10161Fu : 0xF7F9FCu;
        // Behind a 3D model: the edge is darker than the panels around it, the center lifts the model.
        internal uint StudioEdge => dark ? 0x10161Fu : 0xDDE6F0u;
        internal uint StudioCenter => dark ? 0x2A3D54u : 0xF7FAFDu;
        internal uint Sheet => dark ? 0x1B2735u : 0xEDF2F8u;
        internal uint PreviewSheet => dark ? 0x667F99u : 0x9BAEC1u;
        internal uint Grid => dark ? 0x2B394Bu : 0xCDD6E2u;
        internal uint Danger => dark ? 0xFF9AA6u : 0xB42334u;
        internal uint Warning => dark ? 0xFFD289u : 0x8C5007u;
        internal uint Success => dark ? 0x91E4BBu : 0x1C704Au;

        internal IEnumerable<(string Key, uint Color)> GetResources()
        {
            yield return ("ThemeWindow", Window);
            yield return ("ThemeSurface", Surface);
            yield return ("ThemeRaised", Raised);
            yield return ("ThemeInput", Input);
            yield return ("ThemeText", Text);
            yield return ("ThemeMuted", Muted);
            yield return ("ThemeDisabled", Disabled);
            yield return ("ThemeBorder", Border);
            yield return ("ThemeHover", Hover);
            yield return ("ThemeSelected", Selected);
            yield return ("ThemeAccent", Accent);
            yield return ("ThemeAccentFill", AccentFill);
            yield return ("ThemeOnAccent", OnAccent);
            yield return ("ThemeCanvas", Canvas);
            yield return ("ThemeStudioEdge", StudioEdge);
            yield return ("ThemeSheet", Sheet);
            yield return ("ThemePreviewSheet", PreviewSheet);
            yield return ("ThemeGrid", Grid);
            yield return ("ThemeDanger", Danger);
            yield return ("ThemeWarning", Warning);
            yield return ("ThemeSuccess", Success);
        }
    }
}
