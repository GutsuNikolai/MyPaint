namespace Paint;

internal enum ShapeOutlineMode { Solid, None }
internal enum ShapeFillMode { None, Solid }
internal enum BrushStyle { Round, Calligraphy, Marker, Airbrush, Crayon }

internal sealed class PendingShape
{
    public ToolType Tool { get; init; }
    public Point First { get; init; }
    public Point Second { get; init; }
    public int Width { get; set; }
    public int Opacity { get; set; }
    public Color OutlineColor { get; set; }
    public Color FillColor { get; set; }
    public ShapeOutlineMode OutlineMode { get; set; }
    public ShapeFillMode FillMode { get; set; }
    public bool ColorsSwapped { get; init; }
}
