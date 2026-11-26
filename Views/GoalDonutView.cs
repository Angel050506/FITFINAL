
using Microsoft.Maui.Graphics;

namespace FITFINAL.Views;

public class GoalDonutView : ContentView
{
    private readonly GraphicsView graphicsView;
    private readonly DonutDrawable drawable;

    public static readonly BindableProperty ProgressProperty =
        BindableProperty.Create(
            nameof(Progress),
            typeof(double),
            typeof(GoalDonutView),
            0.0,
            propertyChanged: OnProgressChanged);

    public double Progress
    {
        get => (double)GetValue(ProgressProperty);
        set => SetValue(ProgressProperty, value);
    }

    public GoalDonutView()
    {
        drawable = new DonutDrawable();

        graphicsView = new GraphicsView
        {
            Drawable = drawable,
            HeightRequest = 180,
            WidthRequest = 180
        };

        Content = graphicsView;
    }

    private static void OnProgressChanged(
        BindableObject bindable,
        object oldValue,
        object newValue)
    {
        var view = (GoalDonutView)bindable;

        view.drawable.Progress = (double)newValue;
        view.graphicsView.Invalidate();
    }

    private class DonutDrawable : IDrawable
    {
        public double Progress { get; set; }

        public void Draw(ICanvas canvas, RectF dirtyRect)
        {
            float size = Math.Min(dirtyRect.Width, dirtyRect.Height);
            float stroke = 22;

            float x = (dirtyRect.Width - size) / 2 + stroke / 2;
            float y = (dirtyRect.Height - size) / 2 + stroke / 2;

            size -= stroke;

            RectF rect = new RectF(x, y, size, size);

            // Fondo de la dona
            canvas.StrokeSize = stroke;
            canvas.StrokeColor = Color.FromArgb("#DDE8DF");
            canvas.DrawCircle(
                rect.Center.X,
                rect.Center.Y,
                size / 2);

            // Progreso
            if (Progress > 0)
            {
                float angle = (float)Math.Clamp(Progress, 0, 1) * 360;

                canvas.StrokeColor = Color.FromArgb("#57B879");
                canvas.StrokeLineCap = LineCap.Round;

                canvas.DrawArc(
                    rect,
                    -90,
                    -90 + angle,
                    true,
                    false);
            }
        }
    }
}
