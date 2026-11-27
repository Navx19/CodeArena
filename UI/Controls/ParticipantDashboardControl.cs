using System;
using System.ComponentModel;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using CodeArena.Data;
using CodeArena.Models;
using CodeArena.UI.Common;

namespace CodeArena.UI.Controls
{

    public class ParticipantDashboardControl : UserControl
    {
        private readonly IDataService _dataService;
        private readonly Action<string, object?> _navigateCallback;
        private System.Windows.Forms.Timer _timerCountdown = null!;
        private Label _lblCountdown = null!;
        private TimeSpan _timeRemaining = new TimeSpan(2, 18, 44);

        public ParticipantDashboardControl(Action<string, object?> navigateCallback)
        {
            _dataService = DataServiceFactory.GetService();
            _navigateCallback = navigateCallback;
            InitializeComponent();
        }

        private void InitializeComponent()
        {
            if (LicenseManager.UsageMode == LicenseUsageMode.Designtime)
                return;

            Dock = DockStyle.Fill;
            BackColor = Theme.Background;
            AutoScroll = true;

            var user = _dataService.CurrentUser ?? new Participant { Name = "Naiyer" };
            var stats = _dataService.GetParticipantStats(user.PId);

            // Container Panel
            var pnlMain = new Panel
            {
                Dock = DockStyle.Top,
                AutoSize = true,
                Padding = new Padding(36, 28, 36, 36)
            };

            // 1. TOP GREETING HEADER
            var pnlHeader = new Panel
            {
                Dock = DockStyle.Top,
                Height = 80,
                BackColor = Color.Transparent
            };

            var firstName = user.Name.Split(' ')[0];
            var lblGreeting = new Label
            {
                Text = $"Good afternoon, {firstName}",
                Font = Theme.TitleFont,
                ForeColor = Theme.TextPrimary,
                Top = 0,
                Left = 0,
                AutoSize = true
            };

            var lblSubtitle = new Label
            {
                Text = "Here's what is happening across your contests.",
                Font = Theme.BodyFont,
                ForeColor = Theme.TextSecondary,
                Top = 38,
                Left = 0,
                AutoSize = true
            };

            var btnBrowseContests = new ModernButton
            {
                Text = "Browse contests",
                Top = 10,
                Left = 720,
                Width = 150,
                Height = 40,
                CustomBackColor = Theme.Primary,
                CustomForeColor = Color.White
            };
            btnBrowseContests.Click += (s, e) => _navigateCallback("Contests", null);

            pnlHeader.Controls.Add(lblGreeting);
            pnlHeader.Controls.Add(lblSubtitle);
            pnlHeader.Controls.Add(btnBrowseContests);

            // 2. METRIC CARDS ROW
            var pnlMetrics = new FlowLayoutPanel
            {
                Dock = DockStyle.Top,
                Height = 115,
                BackColor = Color.Transparent,
                WrapContents = false,
                AutoScroll = false,
                Margin = new Padding(0, 10, 0, 20)
            };

            var cardRegistered = new StatCardControl("Registered", $"{stats.RegisteredCount:D2}", "2 upcoming") { Width = 205, Margin = new Padding(0, 0, 16, 0) };
            var cardSolved = new StatCardControl("Solved", $"{stats.SolvedCount}", stats.SolvedPercentage) { Width = 205, Margin = new Padding(0, 0, 16, 0) };
            var cardSubmissions = new StatCardControl("Submissions", $"{stats.SubmissionsCount}", stats.SubmissionsTrend) { Width = 205, Margin = new Padding(0, 0, 16, 0) };
            var cardRank = new StatCardControl("Best rank", stats.BestRank, stats.BestRankSubtitle) { Width = 205, Margin = new Padding(0, 0, 0, 0) };

            pnlMetrics.Controls.Add(cardRegistered);
            pnlMetrics.Controls.Add(cardSolved);
            pnlMetrics.Controls.Add(cardSubmissions);
            pnlMetrics.Controls.Add(cardRank);

            // 3. UPCOMING CONTESTS SECTION
            var pnlUpcoming = new Panel
            {
                Dock = DockStyle.Top,
                Height = 220,
                BackColor = Color.Transparent,
                Margin = new Padding(0, 20, 0, 20)
            };

            var lblUpcomingTitle = new Label
            {
                Text = "Upcoming contests",
                Font = Theme.SubtitleFont,
                ForeColor = Theme.TextPrimary,
                Top = 15,
                Left = 0,
                AutoSize = true
            };

            var lblViewAll = new Label
            {
                Text = "View all",
                Font = Theme.SmallBoldFont,
                ForeColor = Theme.Primary,
                Top = 20,
                Left = 810,
                Cursor = Cursors.Hand,
                AutoSize = true
            };
            lblViewAll.Click += (s, e) => _navigateCallback("Contests", null);

            // Contest Card 1: AIUB CodeSprint 2026
            var cardContest1 = CreateContestCard(
                "CS",
                Color.FromArgb(220, 252, 231),
                Color.FromArgb(22, 163, 74),
                "AIUB CodeSprint 2026",
                "University • Onsite",
                "28 Jul • 10:00 AM",
                "Registered",
                55,
                () => _navigateCallback("ContestWorkspace", 1));

            // Contest Card 2: Summer Algorithm Cup
            var cardContest2 = CreateContestCard(
                "AC",
                Color.FromArgb(219, 234, 254),
                Color.FromArgb(37, 99, 235),
                "Summer Algorithm Cup",
                "Open • Online",
                "02 Aug • 7:30 PM",
                "Open",
                135,
                () =>
                {
                    _dataService.RegisterParticipant(user.PId, 2);
                    MessageBox.Show("Successfully registered for Summer Algorithm Cup!", "Registration Confirmed", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    _navigateCallback("Dashboard", null);
                });

            pnlUpcoming.Controls.Add(lblUpcomingTitle);
            pnlUpcoming.Controls.Add(lblViewAll);
            pnlUpcoming.Controls.Add(cardContest1);
            pnlUpcoming.Controls.Add(cardContest2);

            // 4. LATEST ANNOUNCEMENT SECTION
            var pnlAnnouncement = new Panel
            {
                Dock = DockStyle.Top,
                Height = 150,
                BackColor = Color.Transparent,
                Margin = new Padding(0, 10, 0, 20)
            };

            var lblAnnounceTitle = new Label
            {
                Text = "Latest announcement",
                Font = Theme.SubtitleFont,
                ForeColor = Theme.TextPrimary,
                Top = 10,
                Left = 0,
                AutoSize = true
            };

            var cardAnnounce = new ModernCard
            {
                Top = 40,
                Left = 0,
                Width = 870,
                Height = 90,
                Padding = new Padding(0)
            };

            // Accent bar on left
            var pnlBar = new Panel
            {
                Width = 5,
                Dock = DockStyle.Left,
                BackColor = Theme.Primary
            };

            var pnlAnnounceInner = new Panel
            {
                Dock = DockStyle.Fill,
                Padding = new Padding(16, 12, 16, 12)
            };

            var latestAnn = _dataService.GetAnnouncements().FirstOrDefault();
            var lblAnnTitle = new Label
            {
                Text = latestAnn?.Title ?? "Venue updated for AIUB CodeSprint",
                Font = Theme.BodyBoldFont,
                ForeColor = Theme.TextPrimary,
                Dock = DockStyle.Top,
                Height = 22
            };

            var lblAnnDesc = new Label
            {
                Text = latestAnn?.Description ?? "The contest will be held at Annex 7, Lab 4. Please arrive 20 minutes early.",
                Font = Theme.BodyFont,
                ForeColor = Theme.TextSecondary,
                Dock = DockStyle.Fill
            };

            var lblAnnTime = new Label
            {
                Text = $"Published {latestAnn?.FormattedTime ?? "today • 2:10 PM"}",
                Font = Theme.SmallFont,
                ForeColor = Theme.TextMuted,
                Dock = DockStyle.Bottom,
                Height = 18
            };

            pnlAnnounceInner.Controls.Add(lblAnnDesc);
            pnlAnnounceInner.Controls.Add(lblAnnTime);
            pnlAnnounceInner.Controls.Add(lblAnnTitle);

            cardAnnounce.Controls.Add(pnlAnnounceInner);
            cardAnnounce.Controls.Add(pnlBar);

            pnlAnnouncement.Controls.Add(lblAnnounceTitle);
            pnlAnnouncement.Controls.Add(cardAnnounce);

            // 5. NEXT CONTEST COUNTDOWN WIDGET (Bottom left card)
            var pnlNextContest = new ModernCard
            {
                Dock = DockStyle.Top,
                Height = 85,
                Width = 320,
                CardBackColor = Theme.DarkNavbar,
                BorderColor = Color.Transparent,
                Margin = new Padding(0, 10, 0, 0)
            };

            var lblNextLabel = new Label
            {
                Text = "NEXT CONTEST",
                Font = Theme.SmallBoldFont,
                ForeColor = Theme.TextMuted,
                Top = 12,
                Left = 16,
                AutoSize = true
            };

            var lblNextName = new Label
            {
                Text = "AIUB CodeSprint 2026",
                Font = Theme.BodyBoldFont,
                ForeColor = Color.White,
                Top = 32,
                Left = 16,
                AutoSize = true
            };

            _lblCountdown = new Label
            {
                Text = "Ends in 02:18:44",
                Font = Theme.SmallFont,
                ForeColor = Color.FromArgb(148, 163, 184),
                Top = 54,
                Left = 16,
                AutoSize = true
            };

            var btnEnterContest = new ModernButton
            {
                Text = "Enter Workspace",
                Top = 24,
                Left = 680,
                Width = 160,
                Height = 36,
                CustomBackColor = Theme.Primary,
                CustomForeColor = Color.White
            };
            btnEnterContest.Click += (s, e) => _navigateCallback("ContestWorkspace", 1);

            pnlNextContest.Controls.Add(lblNextLabel);
            pnlNextContest.Controls.Add(lblNextName);
            pnlNextContest.Controls.Add(_lblCountdown);
            pnlNextContest.Controls.Add(btnEnterContest);

            // Setup timer for live ticking countdown
            _timerCountdown = new System.Windows.Forms.Timer { Interval = 1000 };
            _timerCountdown.Tick += (s, e) =>
            {
                if (_timeRemaining.TotalSeconds > 0)
                {
                    _timeRemaining = _timeRemaining.Subtract(TimeSpan.FromSeconds(1));
                    _lblCountdown.Text = $"Ends in {_timeRemaining.Hours:D2}:{_timeRemaining.Minutes:D2}:{_timeRemaining.Seconds:D2}";
                }
            };
            _timerCountdown.Start();

            // Add all sections
            pnlMain.Controls.Add(pnlNextContest);
            pnlMain.Controls.Add(pnlAnnouncement);
            pnlMain.Controls.Add(pnlUpcoming);
            pnlMain.Controls.Add(pnlMetrics);
            pnlMain.Controls.Add(pnlHeader);

            Controls.Add(pnlMain);
        }

        private ModernCard CreateContestCard(string badge, Color badgeBg, Color badgeFg, string title, string sub, string schedule, string status, int top, Action onClick)
        {
            var card = new ModernCard
            {
                Top = top,
                Left = 0,
                Width = 870,
                Height = 70,
                Cursor = Cursors.Hand
            };
            card.Click += (s, e) => onClick();

            // Badge circle
            var pnlBadge = new Panel
            {
                Top = 14,
                Left = 16,
                Width = 42,
                Height = 42,
                BackColor = badgeBg
            };
            var lblBadge = new Label
            {
                Text = badge,
                Font = Theme.BodyBoldFont,
                ForeColor = badgeFg,
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleCenter
            };
            pnlBadge.Controls.Add(lblBadge);

            var lblTitle = new Label
            {
                Text = title,
                Font = Theme.BodyBoldFont,
                ForeColor = Theme.TextPrimary,
                Top = 14,
                Left = 70,
                AutoSize = true
            };

            var lblDetails = new Label
            {
                Text = $"{sub}   •   {schedule}",
                Font = Theme.SmallFont,
                ForeColor = Theme.TextSecondary,
                Top = 38,
                Left = 70,
                AutoSize = true
            };

            var statusBadge = new StatusBadge
            {
                Top = 22,
                Left = 760,
                Width = 90,
                Height = 26
            };
            statusBadge.SetStatus(status);

            card.Controls.Add(pnlBadge);
            card.Controls.Add(lblTitle);
            card.Controls.Add(lblDetails);
            card.Controls.Add(statusBadge);

            return card;
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                _timerCountdown?.Stop();
                _timerCountdown?.Dispose();
            }
            base.Dispose(disposing);
        }
    }
}
