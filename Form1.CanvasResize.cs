using System.Drawing.Imaging;

namespace Paint;

public partial class Form1
{
    private enum CanvasResizeMode { None, Width, Height, Both }

    private void ResizeCanvas(Size size, bool saveUndo)
    {
        size = new Size(Math.Max(1, size.Width), Math.Max(1, size.Height));
        if (size == canvasBitmap.Size) return;
        Bitmap resized = new(size.Width, size.Height, PixelFormat.Format32bppArgb);
        using (Graphics graphics = Graphics.FromImage(resized))
        {
            graphics.Clear(settings.CanvasColor);
            graphics.DrawImageUnscaled(canvasBitmap, Point.Empty);
        }
        if (saveUndo) SaveUndoState();
        ReplaceCanvas(resized);
    }

    private CanvasResizeMode HitTestCanvasResizeHandle(Point displayPoint)
    {
        int radius = Math.Max(8, (int)Math.Round(10 * DeviceDpi / 96f));
        Size display = canvasPictureBox.ClientSize;
        bool Near(Point point) => Math.Abs(displayPoint.X - point.X) <= radius
            && Math.Abs(displayPoint.Y - point.Y) <= radius;
        if (Near(new Point(display.Width - 1, display.Height - 1))) return CanvasResizeMode.Both;
        if (Near(new Point(display.Width - 1, display.Height / 2))) return CanvasResizeMode.Width;
        if (Near(new Point(display.Width / 2, display.Height - 1))) return CanvasResizeMode.Height;
        return CanvasResizeMode.None;
    }

    private bool BeginCanvasResize(Point displayPoint)
    {
        CanvasResizeMode mode = HitTestCanvasResizeHandle(displayPoint);
        if (mode == CanvasResizeMode.None) return false;
        FinishInlineText(true);
        canvasResizeMode = mode;
        canvasResizeStartSize = canvasBitmap.Size;
        canvasResizePreviewSize = canvasBitmap.Size;
        canvasPictureBox.Capture = true;
        return true;
    }

    private void UpdateCanvasResize(Point displayPoint)
    {
        if (canvasResizeMode == CanvasResizeMode.None) return;
        const int maximum = 16384;
        Point canvasPoint = ToCanvasPoint(displayPoint);
        int width = canvasResizeMode is CanvasResizeMode.Width or CanvasResizeMode.Both
            ? Math.Clamp(SnapCanvasSize(canvasPoint.X + 1, canvasResizeStartSize.Width), canvasResizeStartSize.Width, maximum)
            : canvasResizeStartSize.Width;
        int height = canvasResizeMode is CanvasResizeMode.Height or CanvasResizeMode.Both
            ? Math.Clamp(SnapCanvasSize(canvasPoint.Y + 1, canvasResizeStartSize.Height), canvasResizeStartSize.Height, maximum)
            : canvasResizeStartSize.Height;
        Size size = new(width, height);
        if (size == canvasResizePreviewSize) return;
        canvasResizePreviewSize = size;
        Bitmap preview = new(width, height, PixelFormat.Format32bppArgb);
        using (Graphics graphics = Graphics.FromImage(preview))
        {
            graphics.Clear(settings.CanvasColor);
            graphics.DrawImageUnscaled(canvasBitmap, Point.Empty);
        }
        canvasResizePreviewBitmap?.Dispose();
        canvasResizePreviewBitmap = preview;
        canvasPictureBox.Image = preview;
        Size displaySize = ToDisplayBounds(new Rectangle(Point.Empty, size)).Size;
        canvasPictureBox.Size = displaySize;
        canvasPanel.AutoScrollMinSize = new Size(displaySize.Width + CanvasMargin * 2,
            displaySize.Height + CanvasMargin * 2);
        toolStatusLabel.Text = $"Новый размер холста: {width} × {height} px";
        canvasPictureBox.Invalidate();
        canvasPanel.Invalidate();
    }

    private static int SnapCanvasSize(int value, int minimum)
    {
        const int step = 5;
        int delta = Math.Max(0, value - minimum);
        return minimum + (int)Math.Round(delta / (double)step) * step;
    }

    private void FinishCanvasResize()
    {
        Size size = canvasResizePreviewSize;
        canvasResizeMode = CanvasResizeMode.None;
        canvasPictureBox.Capture = false;
        canvasPictureBox.Image = canvasBitmap;
        canvasResizePreviewBitmap?.Dispose();
        canvasResizePreviewBitmap = null;
        ResizeCanvas(size, true);
        UpdateStatus();
    }

    private void CancelCanvasResize()
    {
        canvasResizeMode = CanvasResizeMode.None;
        canvasResizePreviewSize = Size.Empty;
        canvasPictureBox.Image = canvasBitmap;
        canvasResizePreviewBitmap?.Dispose();
        canvasResizePreviewBitmap = null;
        UpdateCanvasLayout();
        UpdateStatus();
    }

    private void DrawCanvasResizeHandles(Graphics graphics)
    {
        if (pastedBitmap != null) return;
        Size canvasSize = canvasResizeMode == CanvasResizeMode.None ? canvasBitmap.Size : canvasResizePreviewSize;
        float size = Math.Max(5, 9 / ZoomFactor);
        float right = canvasSize.Width - 1;
        float bottom = canvasSize.Height - 1;
        using Brush brush = new SolidBrush(UiTheme.AccentBorder);
        graphics.FillPolygon(brush, new[]
        {
            new PointF(right - size, canvasSize.Height / 2f - size),
            new PointF(right, canvasSize.Height / 2f),
            new PointF(right - size, canvasSize.Height / 2f + size)
        });
        graphics.FillPolygon(brush, new[]
        {
            new PointF(canvasSize.Width / 2f - size, bottom - size),
            new PointF(canvasSize.Width / 2f, bottom),
            new PointF(canvasSize.Width / 2f + size, bottom - size)
        });
        graphics.FillPolygon(brush, new[]
        {
            new PointF(right - size, bottom), new PointF(right, bottom - size), new PointF(right, bottom)
        });
    }
}
