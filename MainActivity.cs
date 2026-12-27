using Android.App;
using Android.AppWidget;
using Android.Content;
using Android.Graphics;
using Android.OS;
using Android.Widget;

namespace NewYearCountdownM3;

[Activity(
    Label = "@string/app_name",
    MainLauncher = true,
    Exported = true,
    Theme = "@style/AppTheme")]
public class MainActivity : Activity
{
    private Handler? _handler;
    private Action? _tickRunnable;

    private SnowView? _snowView;
    private TextView? _txtHeaderSubtitle;
    private TextView? _txtCountdownHeadline;
    private TextView? _txtDays;
    private TextView? _txtDaysLabel;
    private TextView? _txtHours;
    private TextView? _txtHoursLabel;
    private TextView? _txtMinutes;
    private TextView? _txtMinutesLabel;
    private TextView? _txtSeconds;
    private TextView? _txtSecondsLabel;
    private TextView? _txtProgressPercent;
    private ProgressBar? _progressYear;
    private TextView? _txtCozyPhrase;

    private TextView? _chipPaletteYou;
    private TextView? _chipPaletteWarm;
    private TextView? _chipPaletteForest;
    private TextView? _chipPaletteCream;

    private TextView? _chipSnowOff;
    private TextView? _chipSnowSoft;
    private TextView? _chipSnowCozy;

    private CheckBox? _chkShowPhrase;

    protected override void OnCreate(Bundle? savedInstanceState)
    {
        base.OnCreate(savedInstanceState);
        SetContentView(Resource.Layout.activity_main);

        _snowView = FindViewById<SnowView>(Resource.Id.snowView);
        _txtHeaderSubtitle = FindViewById<TextView>(Resource.Id.txtHeaderSubtitle);
        _txtCountdownHeadline = FindViewById<TextView>(Resource.Id.txtCountdownHeadline);
        _txtDays = FindViewById<TextView>(Resource.Id.txtDays);
        _txtDaysLabel = FindViewById<TextView>(Resource.Id.txtDaysLabel);
        _txtHours = FindViewById<TextView>(Resource.Id.txtHours);
        _txtHoursLabel = FindViewById<TextView>(Resource.Id.txtHoursLabel);
        _txtMinutes = FindViewById<TextView>(Resource.Id.txtMinutes);
        _txtMinutesLabel = FindViewById<TextView>(Resource.Id.txtMinutesLabel);
        _txtSeconds = FindViewById<TextView>(Resource.Id.txtSeconds);
        _txtSecondsLabel = FindViewById<TextView>(Resource.Id.txtSecondsLabel);
        _txtProgressPercent = FindViewById<TextView>(Resource.Id.txtProgressPercent);
        _progressYear = FindViewById<ProgressBar>(Resource.Id.progressYear);
        _txtCozyPhrase = FindViewById<TextView>(Resource.Id.txtCozyPhrase);

        _chipPaletteYou = FindViewById<TextView>(Resource.Id.chipPaletteYou);
        _chipPaletteWarm = FindViewById<TextView>(Resource.Id.chipPaletteWarm);
        _chipPaletteForest = FindViewById<TextView>(Resource.Id.chipPaletteForest);
        _chipPaletteCream = FindViewById<TextView>(Resource.Id.chipPaletteCream);

        _chipSnowOff = FindViewById<TextView>(Resource.Id.chipSnowOff);
        _chipSnowSoft = FindViewById<TextView>(Resource.Id.chipSnowSoft);
        _chipSnowCozy = FindViewById<TextView>(Resource.Id.chipSnowCozy);

        _chkShowPhrase = FindViewById<CheckBox>(Resource.Id.chkShowPhrase);

        var btnAddCompact = FindViewById<Button>(Resource.Id.btnAddCompact);
        var btnAddWide = FindViewById<Button>(Resource.Id.btnAddWide);

        BindChipClick(_chipPaletteYou, () => SelectPalette(ThemeHelper.PaletteYou));
        BindChipClick(_chipPaletteWarm, () => SelectPalette(ThemeHelper.PaletteWarm));
        BindChipClick(_chipPaletteForest, () => SelectPalette(ThemeHelper.PaletteForest));
        BindChipClick(_chipPaletteCream, () => SelectPalette(ThemeHelper.PaletteCream));

        BindChipClick(_chipSnowOff, () => SelectSnowLevel(ThemeHelper.SnowOff));
        BindChipClick(_chipSnowSoft, () => SelectSnowLevel(ThemeHelper.SnowSoft));
        BindChipClick(_chipSnowCozy, () => SelectSnowLevel(ThemeHelper.SnowCozy));

        if (_chkShowPhrase != null)
        {
            _chkShowPhrase.Checked = ThemeHelper.GetShowPhrase(this);
            _chkShowPhrase.CheckedChange += (_, e) =>
            {
                ThemeHelper.SetShowPhrase(this, e.IsChecked);
                WidgetUpdater.UpdateAllWidgets(this);
            };
        }

        if (btnAddCompact != null)
        {
            btnAddCompact.Click += (_, _) => PinWidget(typeof(NewYearWidgetCompactProvider), "компактный виджет 2×2");
        }

        if (btnAddWide != null)
        {
            btnAddWide.Click += (_, _) => PinWidget(typeof(NewYearWidgetWideProvider), "широкий виджет 4×2");
        }

        ApplyPaletteChips(ThemeHelper.GetPalette(this));
        int snowLevel = ThemeHelper.GetSnowLevel(this);
        ApplySnowChips(snowLevel);
        _snowView?.SetSnowLevel(snowLevel);

        _handler = new Handler(Looper.MainLooper!);
        _tickRunnable = () =>
        {
            UpdateCountdownUi();
            _handler?.PostDelayed(_tickRunnable!, 1000);
        };

        UpdateCountdownUi();
        WidgetUpdater.UpdateAllWidgets(this);
    }

    protected override void OnResume()
    {
        base.OnResume();
        UpdateCountdownUi();
        if (_tickRunnable != null)
        {
            _handler?.RemoveCallbacks(_tickRunnable);
            _handler?.PostDelayed(_tickRunnable, 1000);
        }
        _snowView?.StartSnow();
    }

    protected override void OnPause()
    {
        if (_tickRunnable != null)
        {
            _handler?.RemoveCallbacks(_tickRunnable);
        }
        _snowView?.StopSnow();
        base.OnPause();
    }

    protected override void OnStop()
    {
        _snowView?.StopSnow();
        base.OnStop();
    }

    private void UpdateCountdownUi()
    {
        var snapshot = CountdownHelper.GetSnapshot(DateTime.Now);

        if (_txtHeaderSubtitle != null)
        {
            _txtHeaderSubtitle.Text = snapshot.IsNewYearDay
                ? $"Праздничный {snapshot.CurrentYear} год"
                : $"Уютный отсчёт до {snapshot.TargetYear}";
        }

        if (_txtCountdownHeadline != null) _txtCountdownHeadline.Text = snapshot.Headline;

        if (_txtDays != null) _txtDays.Text = snapshot.Days.ToString();
        if (_txtDaysLabel != null) _txtDaysLabel.Text = CountdownHelper.PluralDays(snapshot.Days);

        if (_txtHours != null) _txtHours.Text = snapshot.Hours.ToString("00");
        if (_txtHoursLabel != null) _txtHoursLabel.Text = CountdownHelper.PluralHours(snapshot.Hours);

        if (_txtMinutes != null) _txtMinutes.Text = snapshot.Minutes.ToString("00");
        if (_txtMinutesLabel != null) _txtMinutesLabel.Text = CountdownHelper.PluralMinutes(snapshot.Minutes);

        if (_txtSeconds != null) _txtSeconds.Text = snapshot.Seconds.ToString("00");
        if (_txtSecondsLabel != null) _txtSecondsLabel.Text = CountdownHelper.PluralSeconds(snapshot.Seconds);

        if (_txtProgressPercent != null)
        {
            _txtProgressPercent.Text = $"{snapshot.ProgressPercent:0.0}%";
        }

        if (_progressYear != null)
        {
            _progressYear.Progress = snapshot.ProgressPermille;
        }

        if (_txtCozyPhrase != null)
        {
            _txtCozyPhrase.Text = snapshot.CozyPhrase;
        }
    }

    private void SelectPalette(int palette)
    {
        ThemeHelper.SetPalette(this, palette);
        ApplyPaletteChips(palette);
        WidgetUpdater.UpdateAllWidgets(this);
        Toast.MakeText(this, "Стиль виджетов обновлён", ToastLength.Short)?.Show();
    }

    private void SelectSnowLevel(int level)
    {
        ThemeHelper.SetSnowLevel(this, level);
        ApplySnowChips(level);
        _snowView?.SetSnowLevel(level);
    }

    private void ApplyPaletteChips(int selected)
    {
        StyleChip(_chipPaletteYou, selected == ThemeHelper.PaletteYou);
        StyleChip(_chipPaletteWarm, selected == ThemeHelper.PaletteWarm);
        StyleChip(_chipPaletteForest, selected == ThemeHelper.PaletteForest);
        StyleChip(_chipPaletteCream, selected == ThemeHelper.PaletteCream);
    }

    private void ApplySnowChips(int selected)
    {
        StyleChip(_chipSnowOff, selected == ThemeHelper.SnowOff);
        StyleChip(_chipSnowSoft, selected == ThemeHelper.SnowSoft);
        StyleChip(_chipSnowCozy, selected == ThemeHelper.SnowCozy);
    }

    private void StyleChip(TextView? chip, bool isSelected)
    {
        if (chip == null) return;
        chip.SetBackgroundResource(isSelected
            ? Resource.Drawable.bg_chip_selected
            : Resource.Drawable.bg_chip_unselected);
        chip.SetTextColor(ThemeHelper.GetColor(
            this,
            isSelected ? Resource.Color.accent_on_primary : Resource.Color.text_primary));
        chip.SetTypeface(null, isSelected ? TypefaceStyle.Bold : TypefaceStyle.Normal);
    }

    private static void BindChipClick(TextView? chip, Action onClick)
    {
        if (chip == null) return;
        chip.Click += (_, _) => onClick();
    }

    private void PinWidget(Type providerType, string friendlyName)
    {
        if (OperatingSystem.IsAndroidVersionAtLeast(26))
        {
            var manager = AppWidgetManager.GetInstance(this);
            if (manager != null && manager.IsRequestPinAppWidgetSupported)
            {
                var provider = new ComponentName(this, Java.Lang.Class.FromType(providerType));
                bool requested = manager.RequestPinAppWidget(provider, null, null);
                if (requested)
                {
                    return;
                }
            }
        }

        Toast.MakeText(
            this,
            $"Зажмите рабочий стол → Виджеты → Новый год ({friendlyName})",
            ToastLength.Long)?.Show();
    }
}
