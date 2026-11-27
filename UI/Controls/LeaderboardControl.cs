using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using CodeArena.Data;
using CodeArena.Models;
using CodeArena.UI.Common;

namespace CodeArena.UI.Controls
{
    /// <summary>
    /// Screen 4: Live Leaderboard matching Figma design (media_1789697115913.jpg).
    /// </summary>
    public class LeaderboardControl : UserControl
    {
        private readonly IDataService _dataService;
        private ComboBox _cmbContest = null!;
        private ComboBox _cmbUniversity = null!;
        private TextBox _txtSearch = null!;
        private FlowLayoutPanel _pnlTableRows = null!;
        private System.Windows.Forms.Timer _timerAutoRefresh = null!;
        private int _selectedContestId = 1;

        public LeaderboardControl()
        {
            _dataService = DataServiceFactory.GetService();
            InitializeComponent();
        }

        private void InitializeComponent()
        {
            Dock = DockStyle.Fill;
            BackColor = Theme.Background;
            AutoScroll = true;

            var pnlContainer = new Panel
            {
                Dock = DockStyle.Top,
                AutoSize = true,
                Padding = new Padding(36, 24, 36, 36)
            };

            // 1. HEADER SECTION
            var pnlHeader = new Panel
            {
                Dock = DockStyle.Top,
                Height = 70,
                BackColor = Color.Transparent
            };

            var lblTitle = new Label
            {
                Text = "Live leaderboard",
                Font = Theme.TitleFont,
                ForeColor = Theme.TextPrimary,
                Top = 0,
                Left = 0,
                AutoSize = true
            };

            var badgeLive = new StatusBadge
            {
                Top = 6,
                Left = 205,
                Width = 55,
                Height = 22
            };
            badgeLive.SetStatus("Live");

            var lblSubtitle = new Label
            {
                Text = "AIUB CodeSprint 2026 • rankings use score and submission time",
                Font = Theme.BodyFont,
                ForeColor = Theme.TextSecondary,
                Top = 38,
                Left = 0,
                AutoSize = true
            };

            var lblAutoRefresh = new Label
            {
                Text = "Auto-refresh 15s",
                Font = Theme.SmallFont,
                ForeColor = Theme.TextMuted,
                Top = 10,
                Left = 780,
                AutoSize = true
            };

            pnlHeader.Controls.Add(lblTitle);
            pnlHeader.Controls.Add(badgeLive);
            pnlHeader.Controls.Add(lblSubtitle);
            pnlHeader.Controls.Add(lblAutoRefresh);

            // 2. FILTER CONTROLS BAR
            var cardFilters = new ModernCard
            {
                Dock = DockStyle.Top,
                Height = 75,
                Padding = new Padding(16, 12, 16, 12),
                Margin = new Padding(0, 0, 0, 16)
            };

            var lblContestFilter = new Label { Text = "Contest", Font = Theme.SmallBoldFont, ForeColor = Theme.TextMuted, Top = 10, Left = 16, AutoSize = true };
            _cmbContest = new ComboBox { Top = 28, Left = 16, Width = 210, DropDownStyle = ComboBoxStyle.DropDownList, Font = Theme.BodyFont };
            var contests = _dataService.GetContests();
            foreach (var c in contests)
            {
                _cmbContest.Items.Add(c.Name);
            }
            if (_cmbContest.Items.Count > 0) _cmbContest.SelectedIndex = 0;
            _cmbContest.SelectedIndexChanged += (s, e) =>
            {
                int idx = _cmbContest.SelectedIndex;
                if (idx >= 0 && idx < contests.Count)
                {
                    _selectedContestId = contests[idx].CoId;
                    lblSubtitle.Text = $"{contests[idx].Name} • rankings use score and submission time";
                    LoadLeaderboardData();
                }
            };

            var lblUniFilter = new Label { Text = "University", Font = Theme.SmallBoldFont, ForeColor = Theme.TextMuted, Top = 10, Left = 245, AutoSize = true };
            _cmbUniversity = new ComboBox { Top = 28, Left = 245, Width = 180, DropDownStyle = ComboBoxStyle.DropDownList, Font = Theme.BodyFont };
            _cmbUniversity.Items.AddRange(new object[] { "All universities", "AIUB", "BUET", "NSU", "BRACU", "Dhaka University" });
            _cmbUniversity.SelectedIndex = 0;
            _cmbUniversity.SelectedIndexChanged += (s, e) => LoadLeaderboardData();

            var lblSearch = new Label { Text = "Search participant", Font = Theme.SmallBoldFont, ForeColor = Theme.TextMuted, Top = 10, Left = 445, AutoSize = true };
            _txtSearch = new TextBox { Top = 28, Left = 445, Width = 260, Font = Theme.BodyFont };
            _txtSearch.TextChanged += (s, e) => LoadLeaderboardData();

            var btnExport = new ModernButton
            {
                Text = "Export",
                Top = 20,
                Left = 740,
                Width = 110,
                Height = 36,
                CustomBackColor = Color.White,
                CustomForeColor = Theme.TextPrimary,
                BorderColor = Theme.BorderColor
            };
            btnExport.Click += BtnExport_Click;

            cardFilters.Controls.Add(lblContestFilter);
            cardFilters.Controls.Add(_cmbContest);
            cardFilters.Controls.Add(lblUniFilter);
            cardFilters.Controls.Add(_cmbUniversity);
            cardFilters.Controls.Add(lblSearch);
            cardFilters.Controls.Add(_txtSearch);
            cardFilters.Controls.Add(btnExport);

            // 3. TABLE CARD CONTAINER
            var cardTable = new ModernCard
            {
                Dock = DockStyle.Top,
                AutoSize = true,
                Padding = new Padding(0),
                Margin = new Padding(0, 16, 0, 0)
            };

            // Table Column Header
            var pnlColHeaders = new Panel
            {
                Dock = DockStyle.Top,
                Height = 44,
                BackColor = Color.FromArgb(248, 250, 252),
                Padding = new Padding(24, 0, 24, 0)
            };

            AddHeaderLabel(pnlColHeaders, "Rank", 24, 60);
            AddHeaderLabel(pnlColHeaders, "Participant", 110, 250);
            AddHeaderLabel(pnlColHeaders, "University", 380, 150);
            AddHeaderLabel(pnlColHeaders, "Solved", 570, 70);
            AddHeaderLabel(pnlColHeaders, "Score", 670, 70);
            AddHeaderLabel(pnlColHeaders, "Last submission", 760, 100);

            _pnlTableRows = new FlowLayoutPanel
            {
                Dock = DockStyle.Top,
                AutoSize = true,
                FlowDirection = FlowDirection.TopDown,
                WrapContents = false,
                Padding = new Padding(0)
            };

            cardTable.Controls.Add(_pnlTableRows);
            cardTable.Controls.Add(pnlColHeaders);

            pnlContainer.Controls.Add(cardTable);
            pnlContainer.Controls.Add(cardFilters);
            pnlContainer.Controls.Add(pnlHeader);

            Controls.Add(pnlContainer);

            // Auto-refresh timer (every 15 seconds)
            _timerAutoRefresh = new System.Windows.Forms.Timer { Interval = 15000 };
            _timerAutoRefresh.Tick += (s, e) => LoadLeaderboardData();
            _timerAutoRefresh.Start();

            LoadLeaderboardData();
        }

        private void AddHeaderLabel(Panel parent, string text, int left, int width)
        {
            var lbl = new Label
            {
                Text = text,
                Font = Theme.SmallBoldFont,
                ForeColor = Theme.TextMuted,
                Top = 14,
                Left = left,
                Width = width,
                TextAlign = ContentAlignment.MiddleLeft
            };
            parent.Controls.Add(lbl);
        }

        private void LoadLeaderboardData()
        {
            _pnlTableRows.Controls.Clear();

            string uniFilter = _cmbUniversity.SelectedItem?.ToString() ?? "All universities";
            string search = _txtSearch.Text.Trim();

            var entries = _dataService.GetLeaderboard(_selectedContestId, uniFilter, search);

            foreach (var entry in entries)
            {
                bool isUser = entry.IsCurrentUser;
                var rowPanel = new Panel
                {
                    Width = 868,
                    Height = 56,
                    BackColor = isUser ? Theme.PrimaryLight : Color.White,
                    Margin = new Padding(0)
                };

                // Rank
                var pnlRank = new Panel { Top = 14, Left = 24, Width = 30, Height = 28 };
                if (entry.Rank == 1)
                {
                    pnlRank.BackColor = Color.FromArgb(254, 243, 199);
                    var lblRank1 = new Label { Text = "1", Font = Theme.BodyBoldFont, ForeColor = Color.FromArgb(217, 119, 6), Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleCenter };
                    pnlRank.Controls.Add(lblRank1);
                }
                else
                {
                    var lblRank = new Label { Text = entry.Rank.ToString(), Font = Theme.BodyBoldFont, ForeColor = Theme.TextSecondary, Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleLeft };
                    pnlRank.Controls.Add(lblRank);
                }

                // Avatar
                var avatar = new AvatarControl
                {
                    Initials = entry.Initials,
                    Top = 11,
                    Left = 90,
                    AvatarBackColor = isUser ? Theme.Primary : Color.FromArgb(241, 245, 249),
                    AvatarTextColor = isUser ? Color.White : Theme.TextSecondary
                };

                // Participant Name + "You" badge
                var lblName = new Label
                {
                    Text = entry.ParticipantName,
                    Font = Theme.BodyBoldFont,
                    ForeColor = isUser ? Theme.Primary : Theme.TextPrimary,
                    Top = isUser ? 10 : 18,
                    Left = 135,
                    AutoSize = true
                };

                rowPanel.Controls.Add(pnlRank);
                rowPanel.Controls.Add(avatar);
                rowPanel.Controls.Add(lblName);

                if (isUser)
                {
                    var lblYou = new Label
                    {
                        Text = "You",
                        Font = Theme.SmallBoldFont,
                        ForeColor = Theme.Primary,
                        Top = 30,
                        Left = 135,
                        AutoSize = true
                    };
                    rowPanel.Controls.Add(lblYou);
                }

                // University
                var lblUni = new Label
                {
                    Text = entry.University,
                    Font = Theme.BodyFont,
                    ForeColor = Theme.TextSecondary,
                    Top = 18,
                    Left = 380,
                    Width = 140
                };
                rowPanel.Controls.Add(lblUni);

                // Solved Count
                var lblSolved = new Label
                {
                    Text = entry.SolvedCount.ToString(),
                    Font = Theme.BodyBoldFont,
                    ForeColor = Theme.TextPrimary,
                    Top = 18,
                    Left = 570,
                    Width = 60
                };
                rowPanel.Controls.Add(lblSolved);

                // Total Score
                var lblScore = new Label
                {
                    Text = entry.TotalScore.ToString("F0"),
                    Font = Theme.BodyBoldFont,
                    ForeColor = Theme.TextPrimary,
                    Top = 18,
                    Left = 670,
                    Width = 60
                };
                rowPanel.Controls.Add(lblScore);

                // Last Submission Time
                var lblTime = new Label
                {
                    Text = entry.LastSubmissionTime,
                    Font = Theme.BodyFont,
                    ForeColor = Theme.TextSecondary,
                    Top = 18,
                    Left = 760,
                    Width = 90
                };
                rowPanel.Controls.Add(lblTime);

                // Bottom separator line
                var sep = new Panel { Dock = DockStyle.Bottom, Height = 1, BackColor = Theme.BorderColor };
                rowPanel.Controls.Add(sep);

                _pnlTableRows.Controls.Add(rowPanel);
            }
        }

        private void BtnExport_Click(object? sender, EventArgs e)
        {
            var entries = _dataService.GetLeaderboard(_selectedContestId);
            var sb = new StringBuilder();
            sb.AppendLine("Rank,Participant,University,Solved,Score,LastSubmissionTime");

            foreach (var en in entries)
            {
                sb.AppendLine($"{en.Rank},\"{en.ParticipantName}\",\"{en.University}\",{en.SolvedCount},{en.TotalScore},{en.LastSubmissionTime}");
            }

            try
            {
                string exportPath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Desktop), "CodeArena_Leaderboard.csv");
                File.WriteAllText(exportPath, sb.ToString());
                MessageBox.Show($"Leaderboard exported successfully to:\n{exportPath}", "Export Complete", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Export error: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                _timerAutoRefresh?.Stop();
                _timerAutoRefresh?.Dispose();
            }
            base.Dispose(disposing);
        }
    }
}
