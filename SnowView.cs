using Android.Content;
using Android.Graphics;
using Android.Runtime;
using Android.Util;
using Android.Views;

namespace NewYearCountdownM3;

[Register("com.cozywinter.newyearcountdown.SnowView")]
public sealed class SnowView : View
{
    private const int MaxParticles = 54;

    private struct Snowflake
    {
        public float X;
        public float Y;
        public float Radius;
        public float SpeedY;
        public float DriftAmp;
        public float DriftSpeed;
        public float Phase;
        public int Alpha;
    }

    private readonly Snowflake[] _flakes = new Snowflake[MaxParticles];
    private readonly Paint _paint = new(PaintFlags.AntiAlias);
    private readonly Random _rng = new();

    private int _activeCount = 26;
    private bool _running;
    private int _width;
    private int _height;
    private float _density = 1f;
    private long _lastTimeMs;

    public SnowView(Context context) : base(context)
    {
        Init(context);
    }

    public SnowView(Context context, IAttributeSet? attrs) : base(context, attrs)
    {
        Init(context);
    }

    public SnowView(Context context, IAttributeSet? attrs, int defStyleAttr)
        : base(context, attrs, defStyleAttr)
    {
        Init(context);
    }

    private SnowView(IntPtr javaReference, JniHandleOwnership transfer)
        : base(javaReference, transfer)
    {
        _paint.Color = Color.White;
    }

    private void Init(Context context)
    {
        _density = context.Resources?.DisplayMetrics?.Density ?? 1f;
        _paint.Color = Color.White;
        _paint.SetStyle(Paint.Style.Fill);
        SetLayerType(LayerType.None, null);
    }

    public void SetSnowLevel(int level)
    {
        _activeCount = level switch
        {
            ThemeHelper.SnowOff => 0,
            ThemeHelper.SnowCozy => MaxParticles,
            _ => 26
        };

        if (_activeCount == 0)
        {
            Invalidate();
        }
        else if (_running)
        {
            _lastTimeMs = 0;
            PostInvalidateOnAnimation();
        }
    }

    public void StartSnow()
    {
        if (_running) return;
        _running = true;
        _lastTimeMs = 0;
        PostInvalidateOnAnimation();
    }

    public void StopSnow()
    {
        _running = false;
    }

    protected override void OnSizeChanged(int w, int h, int oldw, int oldh)
    {
        base.OnSizeChanged(w, h, oldw, oldh);
        _width = w;
        _height = h;
        if (w <= 0 || h <= 0) return;

        for (int i = 0; i < MaxParticles; i++)
        {
            ResetFlake(ref _flakes[i], randomY: true);
        }
    }

    private void ResetFlake(ref Snowflake f, bool randomY)
    {
        float sizeScale = 1.4f + (float)_rng.NextDouble() * 3.0f;
        f.Radius = sizeScale * _density;
        f.X = (float)_rng.NextDouble() * _width;
        f.Y = randomY ? (float)_rng.NextDouble() * _height : -f.Radius * 2f;
        f.SpeedY = (18f + (float)_rng.NextDouble() * 34f) * _density;
        f.DriftAmp = (8f + (float)_rng.NextDouble() * 18f) * _density;
        f.DriftSpeed = 0.6f + (float)_rng.NextDouble() * 1.1f;
        f.Phase = (float)(_rng.NextDouble() * Math.PI * 2.0);
        f.Alpha = 90 + _rng.Next(125);
    }

    protected override void OnDraw(Canvas canvas)
    {
        base.OnDraw(canvas);
        if (_activeCount <= 0 || _width <= 0 || _height <= 0) return;

        long now = Environment.TickCount64;
        float dt = _lastTimeMs == 0 ? 0.016f : Math.Clamp((now - _lastTimeMs) / 1000f, 0.004f, 0.05f);
        _lastTimeMs = now;

        float timeSec = now * 0.001f;

        for (int i = 0; i < _activeCount; i++)
        {
            ref Snowflake f = ref _flakes[i];
            if (_running)
            {
                f.Y += f.SpeedY * dt;
                if (f.Y - f.Radius > _height)
                {
                    ResetFlake(ref f, randomY: false);
                }
            }

            float drawX = f.X + (float)Math.Sin(timeSec * f.DriftSpeed + f.Phase) * f.DriftAmp;
            _paint.Alpha = f.Alpha;
            canvas.DrawCircle(drawX, f.Y, f.Radius, _paint);
        }

        if (_running)
        {
            PostInvalidateOnAnimation();
        }
    }
}
