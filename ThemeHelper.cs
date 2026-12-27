using Android.Content;
using Android.Graphics;

namespace NewYearCountdownM3;

internal readonly record struct WidgetPaletteColors(
    int BackgroundResId,
    Color TextPrimary,
    Color TextSecondary,
    Color Accent);

internal static class ThemeHelper
{
    public const string PrefsName = "new_year_countdown_prefs";
    public const string KeyPalette = "widget_palette";
    public const string KeySnowLevel = "snow_level";
    public const string KeyShowPhrase = "show_phrase";

    public const int PaletteYou = 0;
    public const int PaletteWarm = 1;
    public const int PaletteForest = 2;
    public const int PaletteCream = 3;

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

    public static WidgetPaletteColors ResolveWidgetPalette(Context context, int palette)
    {
        return palette switch
        {
            PaletteWarm => new WidgetPaletteColors(
                Resource.Drawable.bg_widget_warm,
                GetColor(context, Resource.Color.widget_warm_text_primary),
                GetColor(context, Resource.Color.widget_warm_text_secondary),
                GetColor(context, Resource.Color.widget_warm_accent)),

            PaletteForest => new WidgetPaletteColors(
                Resource.Drawable.bg_widget_forest,
                GetColor(context, Resource.Color.widget_forest_text_primary),
                GetColor(context, Resource.Color.widget_forest_text_secondary),
                GetColor(context, Resource.Color.widget_forest_accent)),

            PaletteCream => new WidgetPaletteColors(
                Resource.Drawable.bg_widget_cream,
                GetColor(context, Resource.Color.widget_cream_text_primary),
                GetColor(context, Resource.Color.widget_cream_text_secondary),
                GetColor(context, Resource.Color.widget_cream_accent)),

            _ => new WidgetPaletteColors(
                Resource.Drawable.bg_widget_you,
                GetColor(context, Resource.Color.widget_you_text_primary),
                GetColor(context, Resource.Color.widget_you_text_secondary),
                GetColor(context, Resource.Color.widget_you_accent))
        };
    }

    public static Color GetColor(Context context, int colorResId)
    {
        return new Color(context.GetColor(colorResId));
    }
}
