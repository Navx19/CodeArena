using CodeArena.Data;
using CodeArena.Models;
using CodeArena.UI.Common;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace CodeArena.UI.Controls
{
    public partial class ContestCreationControl : UserControl
    {
        private readonly IDataService _dataService;
        private readonly Action<string, object?> _navigateCallback;

        private TextBox _txtName = null!;
        private TextBox _txtVenue = null!;
        private DateTimePicker _dtpStartDate = null!;
        private DateTimePicker _dtpStartTime = null!;
        private DateTimePicker _dtpEndDate = null!;
        private DateTimePicker _dtpEndTime = null!;
        private Button _btnRegOpen = null!;
        private Button _btnRegInvite = null!;
        private Button _btnRegClosed = null!;
        private string _selectedRegPolicy = "Open";
        private TextBox _txtDescription = null!;
        private FlowLayoutPanel _pnlProblemsList = null!;
        private Label _lblTotalPoints = null!;
        private readonly List<ContestProblemItem> _assignedProblems = new();

        private class ContestProblemItem
        {
            public Problem Problem { get; set; } = null!;
            public int Points { get; set; }
        }

        public ContestCreationControl(Action<string, object?> navigateCallback)
        {
            _dataService = DataServiceFactory.GetService();
            _navigateCallback = navigateCallback;

            InitializeComponent();
        }

        private void UpdatePolicyButtons(string policy)
        {
            _selectedRegPolicy = policy;
            _btnRegOpen.BackColor = policy == "Open" ? Theme.PrimaryLight : Color.FromArgb(241, 245, 249);
            _btnRegOpen.ForeColor = policy == "Open" ? Theme.Primary : Theme.TextSecondary;

            _btnRegInvite.BackColor = policy == "Invite only" ? Theme.PrimaryLight : Color.FromArgb(241, 245, 249);
            _btnRegInvite.ForeColor = policy == "Invite only" ? Theme.Primary : Theme.TextSecondary;

            _btnRegClosed.BackColor = policy == "Closed" ? Theme.PrimaryLight : Color.FromArgb(241, 245, 249);
            _btnRegClosed.ForeColor = policy == "Closed" ? Theme.Primary : Theme.TextSecondary;
        }

        private void RefreshAssignedProblems()
        {
            _pnlProblemsList.Controls.Clear();
            int total = 0;

            for (int i = 0; i < _assignedProblems.Count; i++)
            {
                var item = _assignedProblems[i];
                total += item.Points;

                var card = new ModernCard
                {
                    Width = 330,
                    Height = 65,
                    Margin = new Padding(0, 0, 0, 10),
                    Padding = new Padding(12)
                };

                string letter = ((char)('A' + i)).ToString();
                var lblLetter = new Label
                {
                    Text = letter,
                    Font = Theme.BodyBoldFont,
                    ForeColor = Theme.Primary,
                    Top = 14,
                    Left = 12,
                    Width = 20,
                    Height = 20
                };

                var lblTitle = new Label
                {
                    Text = item.Problem.Title,
                    Font = Theme.BodyBoldFont,
                    ForeColor = Theme.TextPrimary,
                    Top = 12,
                    Left = 36,
                    Width = 160,
                    AutoEllipsis = true
                };

                var lblDiff = new Label
                {
                    Text = item.Problem.Difficulty,
                    Font = Theme.SmallFont,
                    ForeColor = Theme.TextMuted,
                    Top = 32,
                    Left = 36,
                    Width = 100
                };

                var txtPts = new NumericUpDown
                {
                    Minimum = 10,
                    Maximum = 500,
                    Value = item.Points,
                    Top = 18,
                    Left = 240,
                    Width = 60,
                    Font = Theme.BodyBoldFont
                };
                txtPts.ValueChanged += (s, e) =>
                {
                    item.Points = (int)txtPts.Value;
                    int newTotal = _assignedProblems.Sum(p => p.Points);
                    _lblTotalPoints.Text = newTotal.ToString();
                };

                var btnRemove = new Label
                {
                    Text = "✕",
                    Font = Theme.SmallBoldFont,
                    ForeColor = Theme.TextMuted,
                    Top = 18,
                    Left = 308,
                    Cursor = Cursors.Hand,
                    AutoSize = true
                };
                btnRemove.Click += (s, e) =>
                {
                    _assignedProblems.Remove(item);
                    RefreshAssignedProblems();
                };

                card.Controls.Add(lblLetter);
                card.Controls.Add(lblTitle);
                card.Controls.Add(lblDiff);
                card.Controls.Add(txtPts);
                card.Controls.Add(btnRemove);

                _pnlProblemsList.Controls.Add(card);
            }

            _lblTotalPoints.Text = total.ToString();
        }

        private void BtnAddProblem_Click(object? sender, EventArgs e)
        {
            var unassigned = _dataService.GetProblems()
                .Where(p => !_assignedProblems.Any(ap => ap.Problem.PrbId == p.PrbId))
                .FirstOrDefault();

            if (unassigned != null)
            {
                _assignedProblems.Add(new ContestProblemItem { Problem = unassigned, Points = unassigned.Points > 0 ? unassigned.Points : 100 });
                RefreshAssignedProblems();
            }
            else
            {
                // Create a generic problem
                int nextId = _dataService.GetProblems().Count + 1;
                var newProb = new Problem
                {
                    PrbId = nextId,
                    LetterCode = ((char)('A' + _assignedProblems.Count)).ToString(),
                    Title = $"Problem {nextId}",
                    Difficulty = "Medium",
                    Points = 100,
                    Statement = "Solve the given challenge efficiently.",
                    SampleInput = "1 2\n3 4",
                    SampleOutput = "7"
                };
                _dataService.AddProblem(newProb);
                _assignedProblems.Add(new ContestProblemItem { Problem = newProb, Points = 100 });
                RefreshAssignedProblems();
            }
        }

        private void InitializeComponent()
        {
            Dock = DockStyle.Fill;
            BackColor = Theme.Background;
            AutoScroll = true;

            var container = new Panel
            {
                Dock = DockStyle.Top,
                AutoSize = true,
                Padding = new Padding(36, 28, 36, 36)
            };

            var title = new Label
            {
                Text = "Create contest",
                AutoSize = true,
                Font = Theme.TitleFont,
                ForeColor = Theme.TextPrimary,
                Location = new Point(0, 0)
            };

            var subtitle = new Label
            {
                Text = "Set up the contest details, schedule, registration policy, and problems.",
                AutoSize = true,
                Font = Theme.BodyFont,
                ForeColor = Theme.TextSecondary,
                Location = new Point(0, 42)
            };

            var details = new GroupBox
            {
                Text = "Contest details",
                Location = new Point(0, 82),
                Size = new Size(690, 230),
                Font = Theme.BodyBoldFont,
                ForeColor = Theme.TextPrimary
            };

            var nameLabel = new Label { Text = "Contest name", AutoSize = true, Location = new Point(20, 34) };
            var nameBox = new TextBox { Location = new Point(20, 58), Width = 300, PlaceholderText = "e.g. AIUB CodeSprint 2026" };
            var venueLabel = new Label { Text = "Venue", AutoSize = true, Location = new Point(355, 34) };
            var venueBox = new TextBox { Location = new Point(355, 58), Width = 290, PlaceholderText = "Online or physical venue" };
            var descriptionLabel = new Label { Text = "Description", AutoSize = true, Location = new Point(20, 98) };
            var descriptionBox = new TextBox
            {
                Location = new Point(20, 122),
                Width = 625,
                Height = 70,
                Multiline = true,
                ScrollBars = ScrollBars.Vertical,
                PlaceholderText = "Describe the contest for participants..."
            };
            details.Controls.AddRange(new Control[] { nameLabel, nameBox, venueLabel, venueBox, descriptionLabel, descriptionBox });

            var schedule = new GroupBox
            {
                Text = "Schedule and registration",
                Location = new Point(0, 328),
                Size = new Size(690, 170),
                Font = Theme.BodyBoldFont,
                ForeColor = Theme.TextPrimary
            };

            var startLabel = new Label { Text = "Start date", AutoSize = true, Location = new Point(20, 34) };
            var startDate = new DateTimePicker { Location = new Point(20, 58), Width = 190, Format = DateTimePickerFormat.Short };
            var endLabel = new Label { Text = "End date", AutoSize = true, Location = new Point(235, 34) };
            var endDate = new DateTimePicker { Location = new Point(235, 58), Width = 190, Format = DateTimePickerFormat.Short };
            var policyLabel = new Label { Text = "Registration policy", AutoSize = true, Location = new Point(450, 34) };
            var policy = new ComboBox { Location = new Point(450, 58), Width = 195, DropDownStyle = ComboBoxStyle.DropDownList };
            policy.Items.AddRange(new object[] { "Open", "Invite only", "Closed" });
            policy.SelectedIndex = 0;
            schedule.Controls.AddRange(new Control[] { startLabel, startDate, endLabel, endDate, policyLabel, policy });

            var problems = new GroupBox
            {
                Text = "Assigned problems",
                Location = new Point(0, 514),
                Size = new Size(690, 125),
                Font = Theme.BodyBoldFont,
                ForeColor = Theme.TextPrimary
            };
            problems.Controls.Add(new Label
            {
                Text = "No problems assigned yet. Add problems after the contest setup is connected to the database.",
                AutoSize = false,
                Size = new Size(630, 42),
                Location = new Point(20, 35),
                ForeColor = Theme.TextSecondary
            });
            var addProblem = new Button { Text = "+ Add problem", Location = new Point(20, 78), AutoSize = true, Enabled = false };
            problems.Controls.Add(addProblem);

            var actions = new FlowLayoutPanel
            {
                Location = new Point(0, 664),
                AutoSize = true,
                FlowDirection = FlowDirection.LeftToRight,
                WrapContents = false
            };
            var saveDraft = new Button { Text = "Save draft", AutoSize = true, Enabled = false };
            var publish = new Button { Text = "Publish contest", AutoSize = true, Enabled = false };
            actions.Controls.Add(saveDraft);
            actions.Controls.Add(publish);

            container.Controls.Add(title);
            container.Controls.Add(subtitle);
            container.Controls.Add(details);
            container.Controls.Add(schedule);
            container.Controls.Add(problems);
            container.Controls.Add(actions);
            Controls.Add(container);
        }

        private void SaveContest(bool publish)
        {
            string name = _txtName.Text.Trim();
            if (string.IsNullOrWhiteSpace(name))
            {
                MessageBox.Show("Please enter a contest name.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var start = _dtpStartDate.Value.Date + _dtpStartTime.Value.TimeOfDay;
            var end = _dtpEndDate.Value.Date + _dtpEndTime.Value.TimeOfDay;

            if (end <= start)
            {
                MessageBox.Show("Contest end time must be after start time.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var contest = new Contest
            {
                Name = name,
                Venue = _txtVenue.Text.Trim(),
                StartTime = start,
                EndTime = end,
                RegistrationPolicy = _selectedRegPolicy,
                Status = publish ? "Live" : "Draft",
                Description = _txtDescription.Text.Trim(),
                RegistrationsCount = 0
            };

            var cpList = _assignedProblems.Select(ap => new ContestProblem
            {
                PrbId = ap.Problem.PrbId,
                Points = ap.Points
            }).ToList();

            _dataService.AddContest(contest, cpList);

            MessageBox.Show($"Contest '{contest.Name}' successfully {(publish ? "published" : "saved as draft")}!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            _navigateCallback("Contests", null);
        }
    }
}
