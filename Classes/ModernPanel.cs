using System.ComponentModel;
using System.Drawing.Drawing2D;

namespace SchoolLibraryManager.Classes;

public class ModernPanel : Panel
{
    [Browsable(false)]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public int Radius { get; set; } = 12;

    [Browsable(false)]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public bool Shadow { get; set; } = true;

    public ModernPanel()
    {
        BackColor = AppTheme.White;
        Padding = new Padding(16);
        DoubleBuffered = true;
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
        Rectangle rect = new(3, 3, Width - 8, Height - 8);
        if (Shadow)
        {
            using SolidBrush shadowBrush = new(Color.FromArgb(24, 15, 23, 42));
            using GraphicsPath shadowPath = AppTheme.RoundedRect(new Rectangle(rect.X + 2, rect.Y + 4, rect.Width, rect.Height), Radius);
            e.Graphics.FillPath(shadowBrush, shadowPath);
        }

        using GraphicsPath path = AppTheme.RoundedRect(rect, Radius);
        using SolidBrush brush = new(BackColor);
        using Pen border = new(AppTheme.BorderGray);
        e.Graphics.FillPath(brush, path);
        e.Graphics.DrawPath(border, path);
    }
}
