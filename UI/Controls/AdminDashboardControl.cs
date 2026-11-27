using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using CodeArena.Data;
using CodeArena.Models;
using CodeArena.UI.Common;

namespace CodeArena.UI.Controls
{
    public class AdminDashboardControl : UserControl
    {
        private readonly IDataService _dataService;
        private readonly Action<string, object?> _navigateCallback;

        private FlowLayoutPanel _pnlContestsList = null!;
        private ComboBox _cmbQuickContest = null!;
        private TextBox _txtQuickTitle = null!;
        private TextBox _txtQuickMessage = null!;

        public AdminDashboardControl(Action<string, object?> navigateCallback)
        {
            _dataService = DataServiceFactory.GetService();
            _navigateCallback = navigateCallback;
            InitializeComponent();
        }

        private void InitializeComponent()
        {
            Dock = DockStyle.Fill;
            BackColor = Theme.Background;
            AutoScroll = true;

            var stats = _dataService.GetAdminStats();

            var pnlContainer = new Panel
            {
                Dock = DockStyle.Top,
                AutoSize = true,
                Padding = new Padding(36, 24, 36, 36)
            };

            // 1. TOP HEADER ROW
            var pnlHeader = new Panel
            {
                Dock = DockStyle.Top,
                Height = 70,
                BackColor = Color.Transparent
            };

            var lblTitle = new Label
            {
                Text = "Admin dashboard",
                Font = Theme.TitleFont,
                ForeColor = Theme.TextPrimary,
                Top = 0,
                Left = 0,
                AutoSize = true
            };

            var lblSubtitle = new Label
            {
                Text = "Monitor users, contests, submissions, and announcements.",
                Font = Theme.BodyFont,
                ForeColor = Theme.TextSecondary,
                Top = 38,
                Left = 0,
                AutoSize = true
            };

            var btnCreateContest = new ModernButton
            {
                Text = "Create contest",
                Top = 10,
                Left = 720,
                Width = 150,
                Height = 40,
                CustomBackColor = Theme.Primary,
                CustomForeColor = Color.White
            };
            btnCreateContest.Click += (s, e) => _navigateCallback("ContestCreation", null);

            pnlHeader.Controls.Add(lblTitle);
            pnlHeader.Controls.Add(lblSubtitle);
            pnlHeader.Controls.Add(btnCreateContest);

            // 2. METRIC CARDS ROW
            var pnlMetrics = new FlowLayoutPanel
            {
                Dock = DockStyle.Top,
                Height = 115,
                BackColor = Color.Transparent,
                WrapContents = false,
                AutoScroll = false,
                Margin = new Padding(0, 0, 0, 20)
            };

            var cardContests = new StatCardControl("Active contests", $"{stats.ActiveContests:D2}", stats.ActiveSubtitle) { Width = 205, Margin = new Padding(0, 0, 16, 0) };
            var cardParticipants = new StatCardControl("Participants", $"{stats.ParticipantsCount}", stats.ParticipantsSubtitle) { Width = 205, Margin = new Padding(0, 0, 16, 0) };
            var cardSubmissions = new StatCardControl("Submissions", $"{stats.SubmissionsCount:N0}", stats.SubmissionsSubtitle) { Width = 205, Margin = new Padding(0, 0, 16, 0) };
            var cardProblems = new StatCardControl("Problems", $"{stats.ProblemsCount}", stats.ProblemsSubtitle) { Width = 205, Margin = new Padding(0, 0, 0, 0) };

            pnlMetrics.Controls.Add(cardContests);
            pnlMetrics.Controls.Add(cardParticipants);
            pnlMetrics.Controls.Add(cardSubmissions);
            pnlMetrics.Controls.Add(cardProblems);

            // 3. TWO COLUMNS: RECENT CONTESTS (LEFT) & QUICK ANNOUNCEMENT (RIGHT)
            var splitTwoCol = new TableLayoutPanel
            {
                Dock = DockStyle.Top,
                Height = 420,
                ColumnCount = 2,
                RowCount = 1,
                BackColor = Color.Transparent
            };
            splitTwoCol.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 64f)); // Recent contests
            splitTwoCol.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 36f)); // Quick announcement

            // --- LEFT COLUMN: RECENT CONTESTS ---
            var cardRecentContests = new ModernCard
            {
                Dock = DockStyle.Fill,
                Padding = new Padding(0),
                Margin = new Padding(0, 0, 16, 0)
            };

            var pnlContestsHeader = new Panel
            {
                Dock = DockStyle.Top,
                Height = 46,
                Padding = new Padding(20, 12, 20, 0)
            };

            var lblRecentTitle = new Label
            {
                Text = "Recent contests",
                Font = Theme.SubtitleFont,
                ForeColor = Theme.TextPrimary,
                Top = 12,
                Left = 20,
                AutoSize = true
            };

            var lblViewAll = new Label
            {
                Text = "View all",
                Font = Theme.SmallBoldFont,
                ForeColor = Theme.Primary,
                Top = 14,
                Left = 460,
                Cursor = Cursors.Hand,
                AutoSize = true
            };
            lblViewAll.Click += (s, e) => _navigateCallback("Contests", null);

            pnlContestsHeader.Controls.Add(lblRecentTitle);
            pnlContestsHeader.Controls.Add(lblViewAll);

            var pnlTableHead = new Panel
            {
                Dock = DockStyle.Top,
                Height = 36,
                BackColor = Color.FromArgb(248, 250, 252),
                Padding = new Padding(20, 0, 20, 0)
            };

            AddHeadLabel(pnlTableHead, "Contest", 20, 150);
            AddHeadLabel(pnlTableHead, "Schedule", 180, 120);
            AddHeadLabel(pnlTableHead, "Registrations", 310, 80);
            AddHeadLabel(pnlTableHead, "Status", 400, 70);
            AddHeadLabel(pnlTableHead, "Actions", 475, 60);

            _pnlContestsList = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                FlowDirection = FlowDirection.TopDown,
                WrapContents = false,
                AutoScroll = true
            };

            LoadRecentContests();

            cardRecentContests.Controls.Add(_pnlContestsList);
            cardRecentContests.Controls.Add(pnlTableHead);
            cardRecentContests.Controls.Add(pnlContestsHeader);

            var cardQuickAnnounce = new ModernCard
            {
                Dock = DockStyle.Fill,
                Padding = new Padding(20)
            };

            var lblQuickTitle = new Label
            {
                Text = "Quick announcement",
                Font = Theme.SubtitleFont,
                ForeColor = Theme.TextPrimary,
                Top = 14,
                Left = 20,
                AutoSize = true
            };

            var lblQuickContest = new Label { Text = "Contest", Font = Theme.SmallBoldFont, ForeColor = Theme.TextMuted, Top = 46, Left = 20, AutoSize = true };
            _cmbQuickContest = new ComboBox { Top = 68, Left = 20, Width = 260, DropDownStyle = ComboBoxStyle.DropDownList, Font = Theme.BodyFont };
            var allContests = _dataService.GetContests();
            foreach (var c in allContests)
            {
                _cmbQuickContest.Items.Add(c.Name);
            }
            if (_cmbQuickContest.Items.Count > 0) _cmbQuickContest.SelectedIndex = 0;

            var lblQuickAnnTitle = new Label { Text = "Title", Font = Theme.SmallBoldFont, ForeColor = Theme.TextMuted, Top = 104, Left = 20, AutoSize = true };
            _txtQuickTitle = new TextBox { Top = 126, Left = 20, Width = 260, Font = Theme.BodyFont, Text = "Venue update" };

            var lblQuickMsg = new Label { Text = "Message", Font = Theme.SmallBoldFont, ForeColor = Theme.TextMuted, Top = 162, Left = 20, AutoSize = true };
            _txtQuickMessage = new TextBox
            {
                Multiline = true,
                ScrollBars = ScrollBars.Vertical,
                Top = 184,
                Left = 20,
                Width = 260,
                Height = 120,
                Font = Theme.BodyFont,
                Text = "Write announcement..."
            };

            var btnPublish = new ModernButton
            {
                Text = "Publish",
                Top = 320,
                Left = 170,
                Width = 110,
                Height = 36,
                CustomBackColor = Theme.Primary,
                CustomForeColor = Color.White
            };
            btnPublish.Click += BtnPublish_Click;

            cardQuickAnnounce.Controls.Add(lblQuickTitle);
            cardQuickAnnounce.Controls.Add(lblQuickContest);
            cardQuickAnnounce.Controls.Add(_cmbQuickContest);
            cardQuickAnnounce.Controls.Add(lblQuickAnnTitle);
            cardQuickAnnounce.Controls.Add(_txtQuickTitle);
            cardQuickAnnounce.Controls.Add(lblQuickMsg);
            cardQuickAnnounce.Controls.Add(_txtQuickMessage);
            cardQuickAnnounce.Controls.Add(btnPublish);

            splitTwoCol.Controls.Add(cardRecentContests, 0, 0);
            splitTwoCol.Controls.Add(cardQuickAnnounce, 1, 0);

            pnlContainer.Controls.Add(splitTwoCol);
            pnlContainer.Controls.Add(pnlMetrics);
            pnlContainer.Controls.Add(pnlHeader);

            Controls.Add(pnlContainer);

            var reviewSubmissionsButton = new Button
            {
                Text = "Review submissions",
                AutoSize = true
            };
            reviewSubmissionsButton.Click += (_, _) =>
            {
                var reviewControl = new AdminSubmissionReviewControl(_dataService)
                {
                    Dock = DockStyle.Fill
                };
                Controls.Clear();
                Controls.Add(reviewControl);
            };
        }

        private void AddHeadLabel(Panel parent, string text, int left, int width)
        {
            var lbl = new Label
            {
                Text = text,
                Font = Theme.SmallBoldFont,
                ForeColor = Theme.TextMuted,
                Top = 10,
                Left = left,
                Width = width,
                TextAlign = ContentAlignment.MiddleLeft
            };
            parent.Controls.Add(lbl);
        }

        private void LoadRecentContests()
        {
            _pnlContestsList.Controls.Clear();
            var contests = _dataService.GetContests().Take(5).ToList();

            foreach (var c in contests)
            {
                var row = new Panel
                {
                    Width = 540,
                    Height = 52,
                    BackColor = Color.White,
                    Margin = new Padding(0)
                };

                var lblName = new Label
                {
                    Text = c.Name,
                    Font = Theme.BodyBoldFont,
                    ForeColor = Theme.TextPrimary,
                    Top = 16,
                    Left = 20,
                    Width = 150,
                    AutoEllipsis = true
                };

                var lblSchedule = new Label
                {
                    Text = c.FormattedSchedule,
                    Font = Theme.SmallFont,
                    ForeColor = Theme.TextSecondary,
                    Top = 16,
                    Left = 180,
                    Width = 120
                };

                var lblRegs = new Label
                {
                    Text = c.RegistrationsCount > 0 ? c.RegistrationsCount.ToString() : "—",
                    Font = Theme.BodyFont,
                    ForeColor = Theme.TextPrimary,
                    Top = 16,
                    Left = 320,
                    Width = 60
                };

                var badgeStatus = new StatusBadge
                {
                    Top = 14,
                    Left = 395,
                    Width = 65,
                    Height = 22
                };
                badgeStatus.SetStatus(c.Status);

                var btnManage = new Label
                {
                    Text = "Manage",
                    Font = Theme.SmallBoldFont,
                    ForeColor = Theme.Primary,
                    Top = 16,
                    Left = 475,
                    Cursor = Cursors.Hand,
                    AutoSize = true
                };
                btnManage.Click += (s, e) => _navigateCallback("ContestWorkspace", c.CoId);

                var sep = new Panel { Dock = DockStyle.Bottom, Height = 1, BackColor = Theme.BorderColor };

                row.Controls.Add(lblName);
                row.Controls.Add(lblSchedule);
                row.Controls.Add(lblRegs);
                row.Controls.Add(badgeStatus);
                row.Controls.Add(btnManage);
                row.Controls.Add(sep);

                _pnlContestsList.Controls.Add(row);
            }
        }

        private void BtnPublish_Click(object? sender, EventArgs e)
        {
            string title = _txtQuickTitle.Text.Trim();
            string msg = _txtQuickMessage.Text.Trim();

            if (string.IsNullOrWhiteSpace(title) || string.IsNullOrWhiteSpace(msg))
            {
                MessageBox.Show("Please enter both title and message.", "Notice", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var contest = _dataService.GetContests().ElementAtOrDefault(_cmbQuickContest.SelectedIndex);

            var ann = new Announcement
            {
                Title = title,
                Description = msg,
                CoId = contest?.CoId ?? 0,
                ContestName = contest?.Name ?? "All contests",
                PublishDate = DateTime.Now,
                Status = "Published",
                NotifyParticipants = true
            };

            _dataService.AddAnnouncement(ann);

            MessageBox.Show("Announcement published successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            _txtQuickTitle.Text = "";
            _txtQuickMessage.Text = "";
        }
    }
}
