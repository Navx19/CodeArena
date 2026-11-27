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
    public class ContestWorkspaceControl : UserControl
    {
        private readonly IDataService _dataService;
        private readonly int _contestId;
        private Contest _contest = null!;
        private List<Problem> _problems = new();
        private Problem? _selectedProblem;

        // UI Controls
        private Label _lblRemaining = null!;
        private TimeSpan _timeRemaining = new TimeSpan(2, 18, 44);
        private System.Windows.Forms.Timer _timerCountdown = null!;

        private FlowLayoutPanel _pnlProblemList = null!;
        private Label _lblProblemTitle = null!;
        private StatusBadge _badgeDifficulty = null!;
        private StatusBadge _badgePoints = null!;
        private Label _lblLimits = null!;
        private Label _lblStatement = null!;
        private TextBox _txtInputFormat = null!;
        private TextBox _txtSampleInput = null!;
        private TextBox _txtSampleOutput = null!;

        private ComboBox _cmbLanguage = null!;
        private TextBox _txtCodeEditor = null!;
        private ModernButton _btnSubmit = null!;
        private StatusBadge _badgeLastVerdict = null!;
        private Label _lblAttemptInfo = null!;

        public ContestWorkspaceControl(int contestId = 1)
        {
            _contestId = contestId;
            _dataService = DataServiceFactory.GetService();
            InitializeComponent();
        }

        private void InitializeComponent()
        {
            Dock = DockStyle.Fill;
            BackColor = Theme.Background;

            _contest = _dataService.GetContestById(_contestId) ?? _dataService.GetContests()[0];
            _problems = _dataService.GetProblemsForContest(_contest.CoId);
            _selectedProblem = _problems.FirstOrDefault(p => p.LetterCode == "B") ?? _problems.FirstOrDefault();

            // 1. TOP STATUS SUB-BAR
            var pnlTopBar = new Panel
            {
                Dock = DockStyle.Top,
                Height = 50,
                BackColor = Color.White,
                Padding = new Padding(24, 10, 24, 10)
            };

            var lblContestName = new Label
            {
                Text = _contest.Name,
                Font = Theme.SubtitleFont,
                ForeColor = Theme.TextPrimary,
                Top = 14,
                Left = 24,
                AutoSize = true
            };

            var badgeLive = new StatusBadge
            {
                Top = 14,
                Left = lblContestName.Right + 120,
                Width = 55,
                Height = 24
            };
            badgeLive.SetStatus("Live");

            _lblRemaining = new Label
            {
                Text = "02:18:44 remaining",
                Font = Theme.BodyBoldFont,
                ForeColor = Theme.LiveText,
                Top = 16,
                Left = 850,
                AutoSize = true
            };

            pnlTopBar.Controls.Add(lblContestName);
            pnlTopBar.Controls.Add(badgeLive);
            pnlTopBar.Controls.Add(_lblRemaining);

            // Timer for workspace remaining time
            _timerCountdown = new System.Windows.Forms.Timer { Interval = 1000 };
            _timerCountdown.Tick += (s, e) =>
            {
                if (_timeRemaining.TotalSeconds > 0)
                {
                    _timeRemaining = _timeRemaining.Subtract(TimeSpan.FromSeconds(1));
                    _lblRemaining.Text = $"{_timeRemaining.Hours:D2}:{_timeRemaining.Minutes:D2}:{_timeRemaining.Seconds:D2} remaining";
                }
            };
            _timerCountdown.Start();

            // 2. MAIN 3-COLUMN WORKSPACE CONTAINER
            var splitMain = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 3,
                RowCount = 1,
                BackColor = Theme.Background,
                Padding = new Padding(16)
            };
            splitMain.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 190f)); // Left Problem Navigator
            splitMain.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 55f));    // Center Problem Viewer
            splitMain.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 45f));    // Right Code Submission

            // --- LEFT COLUMN: PROBLEMS LIST ---
            var pnlLeftCol = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.Transparent,
                Padding = new Padding(0, 0, 12, 0)
            };

            var lblProblemsHeader = new Label
            {
                Text = "PROBLEMS",
                Font = Theme.SmallBoldFont,
                ForeColor = Theme.TextMuted,
                Dock = DockStyle.Top,
                Height = 24
            };

            _pnlProblemList = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                FlowDirection = FlowDirection.TopDown,
                WrapContents = false,
                AutoScroll = true
            };

            RefreshProblemList();
            pnlLeftCol.Controls.Add(_pnlProblemList);
            pnlLeftCol.Controls.Add(lblProblemsHeader);

            // --- CENTER COLUMN: PROBLEM STATEMENT ---
            var pnlCenterCol = new ModernCard
            {
                Dock = DockStyle.Fill,
                AutoScroll = true,
                Padding = new Padding(24),
                Margin = new Padding(0, 0, 12, 0)
            };

            _lblProblemTitle = new Label
            {
                Font = new Font("Segoe UI", 16f, FontStyle.Bold),
                ForeColor = Theme.TextPrimary,
                Top = 18,
                Left = 20,
                AutoSize = true
            };

            var pnlBadges = new FlowLayoutPanel
            {
                Top = 56,
                Left = 20,
                Width = 460,
                Height = 32,
                BackColor = Color.Transparent
            };

            _badgeDifficulty = new StatusBadge { Width = 70, Height = 24 };
            _badgePoints = new StatusBadge { Width = 80, Height = 24 };
            _lblLimits = new Label
            {
                Font = Theme.SmallBoldFont,
                ForeColor = Theme.TextMuted,
                Height = 24,
                TextAlign = ContentAlignment.MiddleLeft,
                AutoSize = true,
                Margin = new Padding(8, 2, 0, 0)
            };

            pnlBadges.Controls.Add(_badgeDifficulty);
            pnlBadges.Controls.Add(_badgePoints);
            pnlBadges.Controls.Add(_lblLimits);

            var lblStatementHeader = new Label
            {
                Text = "Problem statement",
                Font = Theme.BodyBoldFont,
                ForeColor = Theme.TextPrimary,
                Top = 100,
                Left = 20,
                AutoSize = true
            };

            _lblStatement = new Label
            {
                Font = Theme.BodyFont,
                ForeColor = Theme.TextSecondary,
                Top = 126,
                Left = 20,
                Width = 470,
                Height = 65
            };

            var lblInputHeader = new Label
            {
                Text = "Input",
                Font = Theme.BodyBoldFont,
                ForeColor = Theme.TextPrimary,
                Top = 195,
                Left = 20,
                AutoSize = true
            };

            _txtInputFormat = new TextBox
            {
                Multiline = true,
                ReadOnly = true,
                BackColor = Color.FromArgb(248, 250, 252),
                BorderStyle = BorderStyle.None,
                Font = Theme.CodeFont,
                ForeColor = Theme.TextPrimary,
                Top = 220,
                Left = 20,
                Width = 470,
                Height = 55
            };

            var lblSampleHeader = new Label
            {
                Text = "Sample",
                Font = Theme.BodyBoldFont,
                ForeColor = Theme.TextPrimary,
                Top = 285,
                Left = 20,
                AutoSize = true
            };

            // Sample boxes (Dark terminal style as in Figma)
            var pnlSampleBoxes = new Panel
            {
                Top = 310,
                Left = 20,
                Width = 470,
                Height = 120,
                BackColor = Color.Transparent
            };

            var pnlInBox = new Panel
            {
                Left = 0,
                Top = 0,
                Width = 225,
                Height = 115,
                BackColor = Theme.DarkEditor
            };
            var lblSampleInLabel = new Label
            {
                Text = "Input",
                Font = Theme.SmallBoldFont,
                ForeColor = Color.FromArgb(148, 163, 184),
                Top = 8,
                Left = 10,
                AutoSize = true
            };
            _txtSampleInput = new TextBox
            {
                Multiline = true,
                ReadOnly = true,
                BackColor = Theme.DarkEditor,
                ForeColor = Color.White,
                BorderStyle = BorderStyle.None,
                Font = Theme.CodeFont,
                Top = 28,
                Left = 10,
                Width = 205,
                Height = 80
            };
            pnlInBox.Controls.Add(lblSampleInLabel);
            pnlInBox.Controls.Add(_txtSampleInput);

            var pnlOutBox = new Panel
            {
                Left = 240,
                Top = 0,
                Width = 225,
                Height = 115,
                BackColor = Theme.DarkEditor
            };
            var lblSampleOutLabel = new Label
            {
                Text = "Output",
                Font = Theme.SmallBoldFont,
                ForeColor = Color.FromArgb(148, 163, 184),
                Top = 8,
                Left = 10,
                AutoSize = true
            };
            _txtSampleOutput = new TextBox
            {
                Multiline = true,
                ReadOnly = true,
                BackColor = Theme.DarkEditor,
                ForeColor = Color.White,
                BorderStyle = BorderStyle.None,
                Font = Theme.CodeFont,
                Top = 28,
                Left = 10,
                Width = 205,
                Height = 80
            };
            pnlOutBox.Controls.Add(lblSampleOutLabel);
            pnlOutBox.Controls.Add(_txtSampleOutput);

            pnlSampleBoxes.Controls.Add(pnlInBox);
            pnlSampleBoxes.Controls.Add(pnlOutBox);

            pnlCenterCol.Controls.Add(_lblProblemTitle);
            pnlCenterCol.Controls.Add(pnlBadges);
            pnlCenterCol.Controls.Add(lblStatementHeader);
            pnlCenterCol.Controls.Add(_lblStatement);
            pnlCenterCol.Controls.Add(lblInputHeader);
            pnlCenterCol.Controls.Add(_txtInputFormat);

            // --- RIGHT COLUMN: SUBMIT SOLUTION ---
            var pnlRightCol = new ModernCard
            {
                Dock = DockStyle.Fill,
                Padding = new Padding(20)
            };

            var lblSubmitHeader = new Label
            {
                Text = "Submit solution",
                Font = Theme.SubtitleFont,
                ForeColor = Theme.TextPrimary,
                Top = 16,
                Left = 20,
                AutoSize = true
            };

            var lblLang = new Label
            {
                Text = "Language",
                Font = Theme.SmallBoldFont,
                ForeColor = Theme.TextSecondary,
                Top = 48,
                Left = 20,
                AutoSize = true
            };

            _cmbLanguage = new ComboBox
            {
                Top = 70,
                Left = 20,
                Width = 330,
                DropDownStyle = ComboBoxStyle.DropDownList,
                Font = Theme.BodyFont
            };
            _cmbLanguage.Items.AddRange(new object[] { "C# 12", "Java 17", "C++ 20", "Python 3.11", "C 17" });
            _cmbLanguage.SelectedIndex = 0;

            var lblCode = new Label
            {
                Text = "Source code",
                Font = Theme.SmallBoldFont,
                ForeColor = Theme.TextSecondary,
                Top = 110,
                Left = 20,
                AutoSize = true
            };

            // Code Editor Box (Dark styled textarea)
            _txtCodeEditor = new TextBox
            {
                Multiline = true,
                ScrollBars = ScrollBars.Both,
                Top = 132,
                Left = 20,
                Width = 330,
                Height = 220,
                BackColor = Theme.DarkEditor,
                ForeColor = Color.FromArgb(241, 245, 249),
                Font = Theme.CodeFont,
                BorderStyle = BorderStyle.FixedSingle,
                Text = string.Empty
            };

            _btnSubmit = new ModernButton
            {
                Text = "Submit solution",
                Top = 365,
                Left = 20,
                Width = 330,
                Height = 40,
                CustomBackColor = Theme.Primary,
                CustomForeColor = Color.White
            };
            _btnSubmit.Click += BtnSubmit_Click;

            // Verdict info
            var pnlVerdict = new Panel
            {
                Top = 415,
                Left = 20,
                Width = 330,
                Height = 60,
                BackColor = Color.Transparent
            };

            var lblLastVerdictTitle = new Label
            {
                Text = "Last verdict",
                Font = Theme.SmallBoldFont,
                ForeColor = Theme.TextSecondary,
                Top = 8,
                Left = 0,
                AutoSize = true
            };

            _badgeLastVerdict = new StatusBadge
            {
                Top = 4,
                Left = 180,
                Width = 140,
                Height = 26
            };
            _badgeLastVerdict.SetStatus("Wrong answer");

            _lblAttemptInfo = new Label
            {
                Text = "Attempt #2 • 12:44 PM",
                Font = Theme.SmallFont,
                ForeColor = Theme.TextMuted,
                Top = 34,
                Left = 0,
                AutoSize = true
            };

            pnlVerdict.Controls.Add(lblLastVerdictTitle);
            pnlVerdict.Controls.Add(_badgeLastVerdict);
            pnlVerdict.Controls.Add(_lblAttemptInfo);

            pnlRightCol.Controls.Add(lblSubmitHeader);
            pnlRightCol.Controls.Add(lblLang);
            pnlRightCol.Controls.Add(_cmbLanguage);
            pnlRightCol.Controls.Add(lblCode);
            pnlRightCol.Controls.Add(_txtCodeEditor);
            pnlRightCol.Controls.Add(_btnSubmit);
            pnlRightCol.Controls.Add(pnlVerdict);

            // Add columns to split panel
            splitMain.Controls.Add(pnlLeftCol, 0, 0);
            splitMain.Controls.Add(pnlCenterCol, 1, 0);
            splitMain.Controls.Add(pnlRightCol, 2, 0);

            Controls.Add(splitMain);
            Controls.Add(pnlTopBar);

            LoadProblemDetails();
        }

        private void RefreshProblemList()
        {
            _pnlProblemList.Controls.Clear();

            foreach (var prob in _problems)
            {
                bool isSelected = _selectedProblem != null && _selectedProblem.PrbId == prob.PrbId;
                var card = new ModernCard
                {
                    Width = 175,
                    Height = 62,
                    Margin = new Padding(0, 0, 0, 8),
                    CardBackColor = isSelected ? Theme.PrimaryLight : Color.White,
                    BorderColor = isSelected ? Theme.Primary : Theme.BorderColor,
                    Cursor = Cursors.Hand
                };

                var lblLetter = new Label
                {
                    Text = prob.LetterCode,
                    Font = Theme.BodyBoldFont,
                    ForeColor = isSelected ? Theme.Primary : Theme.TextPrimary,
                    Top = 10,
                    Left = 12,
                    Width = 20,
                    Height = 20
                };

                var lblTitle = new Label
                {
                    Text = prob.Title,
                    Font = Theme.BodyBoldFont,
                    ForeColor = isSelected ? Theme.Primary : Theme.TextPrimary,
                    Top = 10,
                    Left = 36,
                    Width = 125,
                    Height = 20,
                    AutoEllipsis = true
                };

                var lblStatus = new Label
                {
                    Text = prob.UserStatus,
                    Font = Theme.SmallFont,
                    ForeColor = prob.UserStatus == "Accepted" ? Color.FromArgb(22, 163, 74) : (prob.UserStatus == "Attempted" ? Theme.Primary : Theme.TextMuted),
                    Top = 32,
                    Left = 36,
                    Width = 120,
                    Height = 18
                };

                card.Controls.Add(lblLetter);
                card.Controls.Add(lblTitle);
                card.Controls.Add(lblStatus);

                card.Click += (s, e) =>
                {
                    _selectedProblem = prob;
                    RefreshProblemList();
                    LoadProblemDetails();
                };

                // Propagate clicks from child labels
                lblLetter.Click += (s, e) => card.PerformClick();
                lblTitle.Click += (s, e) => card.PerformClick();
                lblStatus.Click += (s, e) => card.PerformClick();

                _pnlProblemList.Controls.Add(card);
            }
        }

        private void LoadProblemDetails()
        {
            if (_selectedProblem == null) return;

            PopulateProblemContent(_selectedProblem);

            _lblProblemTitle.Text = $"{_selectedProblem.LetterCode}. {_selectedProblem.Title}";
            _badgeDifficulty.SetStatus(_selectedProblem.Difficulty);
            _badgePoints.BadgeText = $"{_selectedProblem.Points} points";
            _badgePoints.BadgeBackColor = Theme.BlueBg;
            _badgePoints.BadgeTextColor = Theme.BlueText;

            _lblLimits.Text = $"{_selectedProblem.TimeLimit}   •   {_selectedProblem.MemoryLimit}";
            _lblStatement.Text = _selectedProblem.Statement;
            _txtInputFormat.Text = _selectedProblem.InputFormat;
            _txtSampleInput.Text = _selectedProblem.SampleInput;
            _txtSampleOutput.Text = _selectedProblem.SampleOutput;

            // Load last submission for this problem
            var user = _dataService.CurrentUser;
            if (user != null)
            {
                var lastSub = _dataService.GetSubmissions(_contestId, user.PId)
                                          .FirstOrDefault(s => s.PrbId == _selectedProblem.PrbId);
                if (lastSub != null)
                {
                    _badgeLastVerdict.SetStatus(lastSub.Verdict);
                    _lblAttemptInfo.Text = $"Attempt #{lastSub.AttemptNumber} • {lastSub.STime:hh:mm tt}";
                }
                else
                {
                    _badgeLastVerdict.SetStatus("Unsolved");
                    _lblAttemptInfo.Text = "Not yet attempted";
                }
            }
        }

        private static void PopulateProblemContent(Problem problem)
        {
            switch (problem.Title.Trim().ToLowerInvariant())
            {
                case "hello world":
                    problem.Statement = "Write a program that prints Hello, World! to the standard output.";
                    problem.InputFormat = "This problem has no input.";
                    problem.OutputFormat = "Print Hello, World! on a single line.";
                    break;

                case "graph traversal":
                    problem.Statement = "Given an undirected graph with N vertices and M edges, perform a breadth-first traversal starting from vertex 1. Visit adjacent vertices in ascending order and print the traversal order.";
                    problem.InputFormat = "The first line contains N and M. Each of the next M lines contains two integers u and v describing an edge between vertices u and v.";
                    problem.OutputFormat = "Print the vertices in the order they are visited during the breadth-first traversal.";
                    break;
            }
        }

        private void BtnSubmit_Click(object? sender, EventArgs e)
        {
            if (_selectedProblem == null) return;

            var user = _dataService.CurrentUser;
            if (user == null)
            {
                MessageBox.Show("Please sign in first.", "Notice", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            string code = _txtCodeEditor.Text;
            string lang = _cmbLanguage.SelectedItem?.ToString() ?? "C#";

            // Submit and evaluate
            var submission = _dataService.SubmitSolution(user.PId, _contestId, _selectedProblem.PrbId, lang, code);

            _badgeLastVerdict.SetStatus(submission.Verdict);
            _lblAttemptInfo.Text = $"Attempt #{submission.AttemptNumber} • {submission.STime:hh:mm tt}";

            RefreshProblemList();

            string msg = submission.Verdict == "Accepted"
                ? $"🎉 Congratulations! Your solution for '{_selectedProblem.Title}' was Accepted!\nEarned {_selectedProblem.Points} points."
                : $"Solution evaluated: {submission.Verdict}. Test case mismatch on Sample 1.";

            MessageBox.Show(msg, "Submission Result", MessageBoxButtons.OK, submission.Verdict == "Accepted" ? MessageBoxIcon.Information : MessageBoxIcon.Warning);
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
