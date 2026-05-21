using System.Drawing.Drawing2D;

namespace SchoolLibraryManager.Classes;

public static class AppTheme
{
    public static readonly Color DarkBlue = Color.FromArgb(30, 58, 95);
    public static readonly Color LightBlue = Color.FromArgb(59, 130, 246);
    public static readonly Color White = Color.White;
    public static readonly Color LightGray = Color.FromArgb(245, 247, 251);
    public static readonly Color BorderGray = Color.FromArgb(226, 232, 240);
    public static readonly Color TextDark = Color.FromArgb(31, 41, 55);
    public static readonly Color TextMuted = Color.FromArgb(100, 116, 139);
    public static readonly Color Success = Color.FromArgb(34, 197, 94);
    public static readonly Color Warning = Color.FromArgb(245, 158, 11);
    public static readonly Color Danger = Color.FromArgb(239, 68, 68);

    public static Font TitleFont(float size = 18f) => new("Segoe UI Semibold", size, FontStyle.Bold);
    public static Font BodyFont(float size = 10f) => new("Segoe UI", size, FontStyle.Regular);
    public static Font BodyBold(float size = 10f) => new("Segoe UI Semibold", size, FontStyle.Bold);

    public static GraphicsPath RoundedRect(Rectangle bounds, int radius)
    {
        int diameter = radius * 2;
        GraphicsPath path = new();
        path.AddArc(bounds.X, bounds.Y, diameter, diameter, 180, 90);
        path.AddArc(bounds.Right - diameter, bounds.Y, diameter, diameter, 270, 90);
        path.AddArc(bounds.Right - diameter, bounds.Bottom - diameter, diameter, diameter, 0, 90);
        path.AddArc(bounds.X, bounds.Bottom - diameter, diameter, diameter, 90, 90);
        path.CloseFigure();
        return path;
    }
}
