using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using CodeArena.Data;
using CodeArena.Models;

namespace CodeArena.UI.Controls
{
    public sealed class AdminSubmissionReviewControl : UserControl
    {
        private readonly IDataService _dataService;
        private readonly DataGridView _grid = new();
        private readonly ComboBox _verdict = new();
        private readonly NumericUpDown _score = new();
        private readonly Button _save = new();
        private readonly Button _refresh = new();

        public AdminSubmissionReviewControl(IDataService dataService)
        {
            _dataService = dataService ?? throw new ArgumentNullException(nameof(dataService));
            BuildUi();
            LoadSubmissions();
        }

        private void BuildUi()
        {
            Dock = DockStyle.Fill;
            BackColor = Color.White;

            var toolbar = new FlowLayoutPanel
            {
                Dock = DockStyle.Top,
                Height = 48,
                Padding = new Padding(8),
                WrapContents = false
            };

            _verdict.DropDownStyle = ComboBoxStyle.DropDownList;
            _verdict.Width = 170;
            _verdict.Items.AddRange(new object[]
            {
                "Pending",
                "Accepted",
                "Wrong Answer",
                "Time Limit Exceeded",
                "Compilation Error"
            });
            _verdict.SelectedItem = "Pending";

            _score.DecimalPlaces = 2;
            _score.Minimum = 0;
            _score.Maximum = 100;
            _score.Width = 90;

            _save.Text = "Save verdict";
            _save.AutoSize = true;
            _save.Click += SaveVerdict;

            _refresh.Text = "Refresh";
            _refresh.AutoSize = true;
            _refresh.Click += (_, _) => LoadSubmissions();

            toolbar.Controls.Add(new Label { Text = "Verdict:", AutoSize = true, Padding = new Padding(0, 7, 3, 0) });
            toolbar.Controls.Add(_verdict);
            toolbar.Controls.Add(new Label { Text = "Score:", AutoSize = true, Padding = new Padding(12, 7, 3, 0) });
            toolbar.Controls.Add(_score);
            toolbar.Controls.Add(_save);
            toolbar.Controls.Add(_refresh);

            _grid.Dock = DockStyle.Fill;
            _grid.ReadOnly = true;
            _grid.AllowUserToAddRows = false;
            _grid.AllowUserToDeleteRows = false;
            _grid.AutoGenerateColumns = false;
            _grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            _grid.MultiSelect = false;
            _grid.SelectionChanged += GridSelectionChanged;

            AddColumn("SId", "Submission", 85);
            AddColumn("ParticipantName", "Participant", 180);
            AddColumn("ProblemTitle", "Problem", 180);
            AddColumn("Language", "Language", 100);
            AddColumn("STime", "Submitted", 150);
            AddColumn("Verdict", "Verdict", 150);
            AddColumn("Score", "Score", 75);

            Controls.Add(_grid);
            Controls.Add(toolbar);
        }

        private void AddColumn(string property, string header, int width)
        {
            _grid.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = property,
                HeaderText = header,
                Width = width
            });
        }

        private void LoadSubmissions()
        {
            try
            {
                var submissions = _dataService.GetSubmissions();
                _grid.DataSource = submissions;
                if (_grid.Rows.Count > 0)
                    _grid.Rows[0].Selected = true;
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, ex.Message, "Unable to load submissions", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void GridSelectionChanged(object? sender, EventArgs e)
        {
            if (_grid.CurrentRow?.DataBoundItem is not Submission submission)
                return;

            _verdict.SelectedItem = _verdict.Items.Contains(submission.Verdict)
                ? submission.Verdict
                : "Pending";
            _score.Value = Math.Clamp((decimal)submission.Score, _score.Minimum, _score.Maximum);
        }

        private void SaveVerdict(object? sender, EventArgs e)
        {
            if (_grid.CurrentRow?.DataBoundItem is not Submission submission)
            {
                MessageBox.Show(this, "Select a submission first.", "Review submission", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var verdict = _verdict.SelectedItem?.ToString();
            if (string.IsNullOrWhiteSpace(verdict))
                return;

            try
            {
                if (!_dataService.UpdateSubmissionVerdict(submission.SId, verdict, (double)_score.Value))
                {
                    MessageBox.Show(this, "The submission was not found.", "Review submission", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                LoadSubmissions();
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, ex.Message, "Unable to save verdict", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
