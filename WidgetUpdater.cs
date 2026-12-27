using Android.App;
using Android.Appwidget;
using Android.Content;
using Android.Views;
using Android.Widget;

namespace NewYearCountdownM3;

internal static class WidgetUpdater
{
    public const string ActionRefresh = "com.cozywinter.newyearcountdown.ACTION_REFRESH_WIDGETS";

    public static void UpdateAllWidgets(Context context)
    {
        var manager = AppWidgetManager.GetInstance(context);
        if (manager == null) return;

        var compactComponent = new ComponentName(context, Java.Lang.Class.FromType(typeof(NewYearWidgetCompactProvider)));
        var compactIds = manager.GetAppWidgetIds(compactComponent);
        if (compactIds != null)
        {
            foreach (int id in compactIds)
            {
                UpdateCompactWidget(context, manager, id);
            }
        }

        var wideComponent = new ComponentName(context, Java.Lang.Class.FromType(typeof(NewYearWidgetWideProvider)));
        var wideIds = manager.GetAppWidgetIds(wideComponent);
        if (wideIds != null)
        {
            foreach (int id in wideIds)
            {
                UpdateWideWidget(context, manager, id);
            }
        }
    }

    public static void UpdateCompactWidget(Context context, AppWidgetManager manager, int appWidgetId)
    {
        var snapshot = CountdownHelper.GetSnapshot(DateTime.Now);
        var palette = ThemeHelper.ResolveWidgetPalette(context, ThemeHelper.GetPalette(context));

        var views = new RemoteViews(context.PackageName, Resource.Layout.widget_compact);
        views.SetInt(Resource.Id.widgetCompactRoot, "setBackgroundResource", palette.BackgroundResId);

        views.SetInt(Resource.Id.widgetCompactSnowTop, "setColorFilter", palette.Accent.ToArgb());
        views.SetInt(Resource.Id.widgetCompactTree, "setColorFilter", palette.Accent.ToArgb());

        if (snapshot.IsNewYearDay)
        {
            views.SetTextViewText(Resource.Id.widgetCompactNumber, "🎉");
            views.SetTextViewText(Resource.Id.widgetCompactLabel, $"С Новым {snapshot.CurrentYear}!");
            views.SetTextViewText(Resource.Id.widgetCompactYear, "Ура!");
        }
        else
        {
            views.SetTextViewText(Resource.Id.widgetCompactNumber, snapshot.Days.ToString());
            views.SetTextViewText(
                Resource.Id.widgetCompactLabel,
                $"{CountdownHelper.PluralDays(snapshot.Days)} до Нового года");
            views.SetTextViewText(Resource.Id.widgetCompactYear, snapshot.TargetYear.ToString());
        }

        views.SetTextColor(Resource.Id.widgetCompactNumber, palette.TextPrimary.ToArgb());
        views.SetTextColor(Resource.Id.widgetCompactLabel, palette.TextSecondary.ToArgb());
        views.SetTextColor(Resource.Id.widgetCompactYear, palette.Accent.ToArgb());

        views.SetOnClickPendingIntent(Resource.Id.widgetCompactRoot, CreateOpenAppPendingIntent(context, 100 + appWidgetId));

        manager.UpdateAppWidget(appWidgetId, views);
    }

    public static void UpdateWideWidget(Context context, AppWidgetManager manager, int appWidgetId)
    {
        var snapshot = CountdownHelper.GetSnapshot(DateTime.Now);
        var palette = ThemeHelper.ResolveWidgetPalette(context, ThemeHelper.GetPalette(context));
        bool showPhrase = ThemeHelper.GetShowPhrase(context);

        var views = new RemoteViews(context.PackageName, Resource.Layout.widget_wide);
        views.SetInt(Resource.Id.widgetWideRoot, "setBackgroundResource", palette.BackgroundResId);

        views.SetInt(Resource.Id.widgetWideIcon, "setColorFilter", palette.Accent.ToArgb());
        views.SetInt(Resource.Id.widgetWideSnow, "setColorFilter", palette.Accent.ToArgb());
        views.SetInt(Resource.Id.widgetWideRefresh, "setColorFilter", palette.TextSecondary.ToArgb());

        views.SetTextViewText(Resource.Id.widgetWideTitle, snapshot.Headline);
        views.SetTextColor(Resource.Id.widgetWideTitle, palette.TextPrimary.ToArgb());

        views.SetTextViewText(Resource.Id.widgetWideDays, snapshot.Days.ToString());
        views.SetTextViewText(Resource.Id.widgetWideHours, snapshot.Hours.ToString("00"));
        views.SetTextViewText(Resource.Id.widgetWideMinutes, snapshot.Minutes.ToString("00"));

        views.SetTextViewText(Resource.Id.widgetWideDaysLabel, CountdownHelper.PluralDays(snapshot.Days));
        views.SetTextViewText(Resource.Id.widgetWideHoursLabel, CountdownHelper.PluralHours(snapshot.Hours));
        views.SetTextViewText(Resource.Id.widgetWideMinutesLabel, CountdownHelper.PluralMinutes(snapshot.Minutes));

        int primary = palette.TextPrimary.ToArgb();
        int secondary = palette.TextSecondary.ToArgb();

        views.SetTextColor(Resource.Id.widgetWideDays, primary);
        views.SetTextColor(Resource.Id.widgetWideHours, primary);
        views.SetTextColor(Resource.Id.widgetWideMinutes, primary);
        views.SetTextColor(Resource.Id.widgetWideDaysLabel, secondary);
        views.SetTextColor(Resource.Id.widgetWideHoursLabel, secondary);
        views.SetTextColor(Resource.Id.widgetWideMinutesLabel, secondary);

        views.SetProgressBar(Resource.Id.widgetWideProgress, 1000, snapshot.ProgressPermille, false);

        if (showPhrase)
        {
            views.SetViewVisibility(Resource.Id.widgetWideSubtitle, ViewStates.Visible);
            views.SetTextViewText(
                Resource.Id.widgetWideSubtitle,
                $"{snapshot.ProgressPercent:0.0}% года · {snapshot.CozyPhrase}");
            views.SetTextColor(Resource.Id.widgetWideSubtitle, secondary);
        }
        else
        {
            views.SetViewVisibility(Resource.Id.widgetWideSubtitle, ViewStates.Visible);
            views.SetTextViewText(
                Resource.Id.widgetWideSubtitle,
                $"Прогресс года: {snapshot.ProgressPercent:0.0}%");
            views.SetTextColor(Resource.Id.widgetWideSubtitle, secondary);
        }

        views.SetOnClickPendingIntent(Resource.Id.widgetWideRoot, CreateOpenAppPendingIntent(context, 200 + appWidgetId));
        views.SetOnClickPendingIntent(Resource.Id.widgetWideRefresh, CreateRefreshPendingIntent(context, 300 + appWidgetId));

        manager.UpdateAppWidget(appWidgetId, views);
    }

    private static PendingIntent CreateOpenAppPendingIntent(Context context, int requestCode)
    {
        var intent = new Intent(context, typeof(MainActivity));
        intent.SetFlags(ActivityFlags.NewTask | ActivityFlags.ClearTop);
        return PendingIntent.GetActivity(
            context,
            requestCode,
            intent,
            PendingIntentFlags.UpdateCurrent | PendingIntentFlags.Immutable)!;
    }

    private static PendingIntent CreateRefreshPendingIntent(Context context, int requestCode)
    {
        var intent = new Intent(context, typeof(NewYearWidgetWideProvider));
        intent.SetAction(ActionRefresh);
        return PendingIntent.GetBroadcast(
            context,
            requestCode,
            intent,
            PendingIntentFlags.UpdateCurrent | PendingIntentFlags.Immutable)!;
    }
}
