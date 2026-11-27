using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace CodeArena.UI.Common
{

    public class ModernCard : Panel
    {
        public int CornerRadius { get; set; } = 12;
        public Color BorderColor { get; set; } = Theme.BorderColor;
        public int BorderWidth { get; set; } = 1;
        public Color CardBackColor { get; set; } = Theme.Surface;

        public ModernCard()
        {
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
            BackColor = Color.Transparent;
            Padding = new Padding(16);
        }
        public void PerformClick()
        {
            // Raise the Click event handlers
            OnClick(EventArgs.Empty);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            var bounds = new Rectangle(0, 0, Width - 1, Height - 1);

            using var brush = new SolidBrush(CardBackColor);
            Theme.FillRoundedRectangle(e.Graphics, brush, bounds, CornerRadius);

            if (BorderWidth > 0 && BorderColor != Color.Transparent)
            {
                using var pen = new Pen(BorderColor, BorderWidth);
                Theme.DrawRoundedRectangle(e.Graphics, pen, bounds, CornerRadius);
            }

            base.OnPaint(e);
        }
    }

    public class ModernButton : Button
    {
        public int CornerRadius { get; set; } = 8;
        public Color CustomBackColor { get; set; } = Theme.Primary;
        public Color CustomForeColor { get; set; } = Color.White;
        public Color HoverBackColor { get; set; } = Theme.PrimaryHover;
        public Color BorderColor { get; set; } = Color.Transparent;

        private bool _isHovered;

        public ModernButton()
        {
            FlatStyle = FlatStyle.Flat;
            FlatAppearance.BorderSize = 0;
            BackColor = CustomBackColor;
            ForeColor = CustomForeColor;
            Font = Theme.BodyBoldFont;
            Cursor = Cursors.Hand;
            Height = 38;
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer, true);
        }

        protected override void OnMouseEnter(EventArgs e)
        {
            _isHovered = true;
            Invalidate();
            base.OnMouseEnter(e);
        }

        protected override void OnMouseLeave(EventArgs e)
        {
            _isHovered = false;
            Invalidate();
            base.OnMouseLeave(e);
        }

        protected override void OnPaint(PaintEventArgs pevent)
        {
            pevent.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            var bounds = new Rectangle(0, 0, Width - 1, Height - 1);

            Color currentBack = _isHovered ? HoverBackColor : CustomBackColor;
            using var brush = new SolidBrush(currentBack);
            Theme.FillRoundedRectangle(pevent.Graphics, brush, bounds, CornerRadius);

            if (BorderColor != Color.Transparent)
            {
                using var pen = new Pen(BorderColor, 1);
                Theme.DrawRoundedRectangle(pevent.Graphics, pen, bounds, CornerRadius);
            }

            TextRenderer.DrawText(
                pevent.Graphics,
                Text,
                Font,
                bounds,
                CustomForeColor,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine);
        }
    }

    public class StatusBadge : Control
    {
        private string _badgeText = "Status";
        public string BadgeText
        {
            get => _badgeText;
            set { _badgeText = value; Invalidate(); }
        }

        public Color BadgeBackColor { get; set; } = Theme.SuccessBg;
        public Color BadgeTextColor { get; set; } = Theme.SuccessText;
        public int CornerRadius { get; set; } = 10;

        public StatusBadge()
        {
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer, true);
            Font = Theme.SmallBoldFont;
            Size = new Size(80, 24);
        }

        public void SetStatus(string status)
        {
            BadgeText = status;
            switch (status.ToLowerInvariant())
            {
                case "live":
                    BadgeBackColor = Theme.LiveBg;
                    BadgeTextColor = Theme.LiveText;
                    break;
                case "registered":
                case "accepted":
                case "active":
                case "published":
                    BadgeBackColor = Theme.SuccessBg;
                    BadgeTextColor = Theme.SuccessText;
                    break;
                case "open":
                case "attempted":
                case "organizer":
                    BadgeBackColor = Theme.BlueBg;
                    BadgeTextColor = Theme.BlueText;
                    break;
                case "medium":
                case "pending":
                    BadgeBackColor = Theme.OrangeBg;
                    BadgeTextColor = Theme.OrangeText;
                    break;
                case "draft":
                case "ended":
                case "unsolved":
                default:
                    BadgeBackColor = Theme.DraftBg;
                    BadgeTextColor = Theme.DraftText;
                    break;
                case "wrong answer":
                case "blocked":
                case "rejected":
                    BadgeBackColor = Theme.LiveBg;
                    BadgeTextColor = Theme.LiveText;
                    break;
            }
            Invalidate();
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            var bounds = new Rectangle(0, 0, Width - 1, Height - 1);

            using var brush = new SolidBrush(BadgeBackColor);
            Theme.FillRoundedRectangle(e.Graphics, brush, bounds, CornerRadius);

            TextRenderer.DrawText(
                e.Graphics,
                BadgeText,
                Font,
                bounds,
                BadgeTextColor,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
        }
    }
    public class StatCardControl : ModernCard
    {
        private readonly Label _lblTitle;
        private readonly Label _lblValue;
        private readonly Label _lblSubtitle;

        public StatCardControl(string title, string value, string subtitle)
        {
            Height = 100;
            Width = 180;
            Padding = new Padding(14);

            _lblTitle = new Label
            {
                Text = title,
                Font = Theme.SmallFont,
                ForeColor = Theme.TextSecondary,
                Dock = DockStyle.Top,
                Height = 18
            };

            _lblValue = new Label
            {
                Text = value,
                Font = Theme.StatNumberFont,
                ForeColor = Theme.TextPrimary,
                Dock = DockStyle.Fill
            };

            _lblSubtitle = new Label
            {
                Text = subtitle,
                Font = Theme.SmallFont,
                ForeColor = Theme.TextMuted,
                Dock = DockStyle.Bottom,
                Height = 18
            };

            Controls.Add(_lblValue);
            Controls.Add(_lblSubtitle);
            Controls.Add(_lblTitle);
        }

        public void UpdateData(string value, string subtitle)
        {
            _lblValue.Text = value;
            _lblSubtitle.Text = subtitle;
        }
    }

    public class AvatarControl : Control
    {
        public string Initials { get; set; } = "NF";
        public Color AvatarBackColor { get; set; } = Theme.PrimaryLight;
        public Color AvatarTextColor { get; set; } = Theme.Primary;

        public AvatarControl()
        {
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer, true);
            Size = new Size(34, 34);
            Font = Theme.SmallBoldFont;
            Cursor = Cursors.Hand;
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            var bounds = new Rectangle(0, 0, Width - 1, Height - 1);

            using var brush = new SolidBrush(AvatarBackColor);
            e.Graphics.FillEllipse(brush, bounds);

            TextRenderer.DrawText(
                e.Graphics,
                Initials,
                Font,
                bounds,
                AvatarTextColor,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
        }
    }
}
