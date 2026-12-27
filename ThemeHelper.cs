using Android.Content;
using Android.Graphics;

namespace NewYearCountdownM3;

internal readonly record struct WidgetPaletteColors(
    int BackgroundResId,
    int BadgeBgResId,
    int TipBgResId,
    int PillBgResId,
    Color BadgeIconColor,
    Color TextPrimary,
    Color TextSecondary,
    Color Accent,
    Color TipText);

internal static class ThemeHelper
{
    public const string PrefsName = "new_year_countdown_prefs";
    public const string KeyPalette = "widget_palette";
    public const string KeySnowLevel = "snow_level";
    public const string KeyShowPhrase = "show_phrase";
    public const string KeyWidgetSnow = "widget_snow";

    public const int PaletteYou = 0;
    public const int PaletteFrost = 1;
    public const int PaletteCream = 2;
    public const int PaletteWine = 3;

    public const int SnowOff = 0;
    public const int SnowSoft = 1;
    public const int SnowCozy = 2;

    public static int GetPalette(Context context)
    {
        var prefs = context.GetSharedPreferences(PrefsName, FileCreationMode.Private);
        return prefs?.GetInt(KeyPalette, PaletteYou) ?? PaletteYou;
    }

    public static void SetPalette(Context context, int palette)
    {
        var prefs = context.GetSharedPreferences(PrefsName, FileCreationMode.Private);
        prefs?.Edit()?.PutInt(KeyPalette, palette)?.Apply();
    }

    public static int GetSnowLevel(Context context)
    {
        var prefs = context.GetSharedPreferences(PrefsName, FileCreationMode.Private);
        return prefs?.GetInt(KeySnowLevel, SnowSoft) ?? SnowSoft;
    }

    public static void SetSnowLevel(Context context, int level)
    {
        var prefs = context.GetSharedPreferences(PrefsName, FileCreationMode.Private);
        prefs?.Edit()?.PutInt(KeySnowLevel, level)?.Apply();
    }

    public static bool GetShowPhrase(Context context)
    {
        var prefs = context.GetSharedPreferences(PrefsName, FileCreationMode.Private);
        return prefs?.GetBoolean(KeyShowPhrase, true) ?? true;
    }

    public static void SetShowPhrase(Context context, bool show)
    {
        var prefs = context.GetSharedPreferences(PrefsName, FileCreationMode.Private);
        prefs?.Edit()?.PutBoolean(KeyShowPhrase, show)?.Apply();
    }

    public static bool GetWidgetSnow(Context context)
    {
        var prefs = context.GetSharedPreferences(PrefsName, FileCreationMode.Private);
        return prefs?.GetBoolean(KeyWidgetSnow, true) ?? true;
    }

    public static void SetWidgetSnow(Context context, bool enabled)
    {
        var prefs = context.GetSharedPreferences(PrefsName, FileCreationMode.Private);
        prefs?.Edit()?.PutBoolean(KeyWidgetSnow, enabled)?.Apply();
    }

    public static WidgetPaletteColors ResolveWidgetPalette(Context context, int palette)
    {
        return palette switch
        {
            PaletteFrost => new WidgetPaletteColors(
                Resource.Drawable.bg_widget_frost,
                Resource.Drawable.bg_badge_frost,
                Resource.Drawable.bg_tip_frost,
                Resource.Drawable.bg_pill_frost,
                GetColor(context, Resource.Color.widget_frost_badge_icon),
                GetColor(context, Resource.Color.widget_frost_text_primary),
                GetColor(context, Resource.Color.widget_frost_text_secondary),
                GetColor(context, Resource.Color.widget_frost_accent),
                GetColor(context, Resource.Color.widget_frost_tip_text)),

            PaletteCream => new WidgetPaletteColors(
                Resource.Drawable.bg_widget_cream,
                Resource.Drawable.bg_badge_cream,
                Resource.Drawable.bg_tip_cream,
                Resource.Drawable.bg_pill_cream,
                GetColor(context, Resource.Color.widget_cream_badge_icon),
                GetColor(context, Resource.Color.widget_cream_text_primary),
                GetColor(context, Resource.Color.widget_cream_text_secondary),
                GetColor(context, Resource.Color.widget_cream_accent),
                GetColor(context, Resource.Color.widget_cream_tip_text)),

            PaletteWine => new WidgetPaletteColors(
                Resource.Drawable.bg_widget_wine,
                Resource.Drawable.bg_badge_wine,
                Resource.Drawable.bg_tip_wine,
                Resource.Drawable.bg_pill_wine,
                GetColor(context, Resource.Color.widget_wine_badge_icon),
                GetColor(context, Resource.Color.widget_wine_text_primary),
                GetColor(context, Resource.Color.widget_wine_text_secondary),
                GetColor(context, Resource.Color.widget_wine_accent),
                GetColor(context, Resource.Color.widget_wine_tip_text)),

            _ => new WidgetPaletteColors(
                Resource.Drawable.bg_widget_you,
                Resource.Drawable.bg_badge_you,
                Resource.Drawable.bg_tip_you,
                Resource.Drawable.bg_pill_you,
                GetColor(context, Resource.Color.widget_you_badge_icon),
                GetColor(context, Resource.Color.widget_you_text_primary),
                GetColor(context, Resource.Color.widget_you_text_secondary),
                GetColor(context, Resource.Color.widget_you_accent),
                GetColor(context, Resource.Color.widget_you_tip_text))
        };
    }

    public static Color GetColor(Context context, int colorResId)
    {
        return new Color(context.GetColor(colorResId));
    }
}
