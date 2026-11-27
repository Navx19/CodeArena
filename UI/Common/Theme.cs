using System.Drawing;
using System.Drawing.Drawing2D;

namespace CodeArena.UI.Common
{
    /// <summary>
    /// Design system and theme matching the Figma UI specifications.
    /// </summary>
    public static class Theme
    {
        // Colors
        public static readonly Color Primary = Color.FromArgb(79, 70, 229);         // #4F46E5 Indigo
        public static readonly Color PrimaryHover = Color.FromArgb(67, 56, 202);    // #4338CA
        public static readonly Color PrimaryLight = Color.FromArgb(238, 242, 255);  // #EEF2FF
        public static readonly Color Background = Color.FromArgb(248, 250, 252);    // #F8FAFC
        public static readonly Color Surface = Color.White;
        public static readonly Color DarkNavbar = Color.FromArgb(15, 23, 42);       // #0F172A
        public static readonly Color DarkEditor = Color.FromArgb(17, 24, 39);       // #111827
        public static readonly Color DarkCard = Color.FromArgb(30, 41, 59);         // #1E293B

        public static readonly Color TextPrimary = Color.FromArgb(15, 23, 42);      // #0F172A
        public static readonly Color TextSecondary = Color.FromArgb(100, 116, 139); // #64748B
        public static readonly Color TextMuted = Color.FromArgb(148, 163, 184);     // #94A3B8
        public static readonly Color BorderColor = Color.FromArgb(226, 232, 240);   // #E2E8F0

        // Status pill colors
        public static readonly Color LiveBg = Color.FromArgb(254, 226, 226);       // Light red
        public static readonly Color LiveText = Color.FromArgb(220, 38, 38);       // Red
        public static readonly Color SuccessBg = Color.FromArgb(220, 252, 231);    // Light green
        public static readonly Color SuccessText = Color.FromArgb(22, 163, 74);    // Green
        public static readonly Color BlueBg = Color.FromArgb(219, 234, 254);       // Light blue
        public static readonly Color BlueText = Color.FromArgb(37, 99, 235);       // Blue
        public static readonly Color OrangeBg = Color.FromArgb(254, 243, 199);     // Light yellow/orange
        public static readonly Color OrangeText = Color.FromArgb(217, 119, 6);     // Dark orange
        public static readonly Color DraftBg = Color.FromArgb(241, 245, 249);      // Slate 100
        public static readonly Color DraftText = Color.FromArgb(71, 85, 105);      // Slate 600

        // Fonts
        public static readonly Font TitleFont = new Font("Segoe UI", 18f, FontStyle.Bold);
        public static readonly Font SubtitleFont = new Font("Segoe UI", 13f, FontStyle.Bold);
        public static readonly Font SectionFont = new Font("Segoe UI", 11f, FontStyle.Bold);
        public static readonly Font BodyBoldFont = new Font("Segoe UI", 9.5f, FontStyle.Bold);
        public static readonly Font BodyFont = new Font("Segoe UI", 9.5f, FontStyle.Regular);
        public static readonly Font SmallFont = new Font("Segoe UI", 8.5f, FontStyle.Regular);
        public static readonly Font SmallBoldFont = new Font("Segoe UI", 8.5f, FontStyle.Bold);
        public static readonly Font StatNumberFont = new Font("Segoe UI", 22f, FontStyle.Bold);
        public static readonly Font CodeFont = new Font("Consolas", 10f, FontStyle.Regular);

        // Drawing helpers for rounded shapes
        public static GraphicsPath CreateRoundedRectanglePath(Rectangle bounds, int radius)
        {
            var path = new GraphicsPath();
            int diameter = radius * 2;
            var arc = new Rectangle(bounds.Location, new Size(diameter, diameter));

            // Top left
            path.AddArc(arc, 180, 90);

            // Top right
            arc.X = bounds.Right - diameter;
            path.AddArc(arc, 270, 90);

            // Bottom right
            arc.Y = bounds.Bottom - diameter;
            path.AddArc(arc, 0, 90);

            // Bottom left
            arc.X = bounds.Left;
            path.AddArc(arc, 90, 90);

            path.CloseFigure();
            return path;
        }

        public static void DrawRoundedRectangle(Graphics g, Pen pen, Rectangle bounds, int radius)
        {
            g.SmoothingMode = SmoothingMode.AntiAlias;
            using var path = CreateRoundedRectanglePath(bounds, radius);
            g.DrawPath(pen, path);
        }

        public static void FillRoundedRectangle(Graphics g, Brush brush, Rectangle bounds, int radius)
        {
            g.SmoothingMode = SmoothingMode.AntiAlias;
            using var path = CreateRoundedRectanglePath(bounds, radius);
            g.FillPath(brush, path);
        }
    }
}
