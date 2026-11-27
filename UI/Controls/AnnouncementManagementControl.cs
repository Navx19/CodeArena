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
    public class AnnouncementManagementControl : UserControl
    {
        private readonly IDataService _dataService;
        private FlowLayoutPanel _pnlAnnouncementsList = null!;

        // Right Editor Controls
        private StatusBadge _badgeStatus = null!;
        private ComboBox _cmbContest = null!;
        private TextBox _txtTitle = null!;
        private TextBox _txtMessage = null!;
        private DateTimePicker _dtpPublish = null!;
        private CheckBox _chkNotify = null!;
        private Announcement? _currentEditingAnnouncement;

        public AnnouncementManagementControl()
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

            // 1. HEADER ROW
            var pnlHeader = new Panel
            {
                Dock = DockStyle.Top,
                Height = 70,
                BackColor = Color.Transparent
            };

            var lblTitle = new Label
            {
                Text = "Announcements",
                Font = Theme.TitleFont,
                ForeColor = Theme.TextPrimary,
                Top = 0,
                Left = 0,
                AutoSize = true
            };

            var lblSubtitle = new Label
            {
                Text = "Create, edit, publish, and remove contest updates.",
                Font = Theme.BodyFont,
                ForeColor = Theme.TextSecondary,
                Top = 38,
                Left = 0,
                AutoSize = true
            };

            var btnNewAnn = new ModernButton
            {
                Text = "+ New announcement",
                Top = 10,
                Left = 690,
                Width = 180,
                Height = 40,
                CustomBackColor = Theme.Primary,
                CustomForeColor = Color.White
            };
            btnNewAnn.Click += (s, e) => PopulateEditor(null);

            pnlHeader.Controls.Add(lblTitle);
            pnlHeader.Controls.Add(lblSubtitle);
            pnlHeader.Controls.Add(btnNewAnn);

            // 2. TWO COLUMNS: PUBLISHED & DRAFTS (LEFT) & EDIT ANNOUNCEMENT (RIGHT)
            var splitTwoCol = new TableLayoutPanel
            {
                Dock = DockStyle.Top,
                Height = 550,
                ColumnCount = 2,
                RowCount = 1,
                BackColor = Color.Transparent
            };
            splitTwoCol.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 42f)); // Left list
            splitTwoCol.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 58f)); // Right editor

            // --- LEFT COLUMN: PUBLISHED & DRAFTS LIST ---
            var cardList = new ModernCard
            {
                Dock = DockStyle.Fill,
                Padding = new Padding(16),
                Margin = new Padding(0, 0, 16, 0)
            };

            var lblListTitle = new Label
            {
                Text = "Published & drafts",
                Font = Theme.SubtitleFont,
                ForeColor = Theme.TextPrimary,
                Dock = DockStyle.Top,
                Height = 35
            };

            _pnlAnnouncementsList = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                FlowDirection = FlowDirection.TopDown,
                WrapContents = false,
                AutoScroll = true
            };

            cardList.Controls.Add(_pnlAnnouncementsList);
            cardList.Controls.Add(lblListTitle);

            // --- RIGHT COLUMN: EDIT ANNOUNCEMENT ---
            var cardEditor = new ModernCard
            {
                Dock = DockStyle.Fill,
                Padding = new Padding(24)
            };

            var pnlEditHead = new Panel { Dock = DockStyle.Top, Height = 40 };
            var lblEditTitle = new Label { Text = "Edit announcement", Font = Theme.SubtitleFont, ForeColor = Theme.TextPrimary, Top = 4, Left = 0, AutoSize = true };
            _badgeStatus = new StatusBadge { Top = 4, Left = 380, Width = 85, Height = 24 };
            _badgeStatus.SetStatus("Published");
            pnlEditHead.Controls.Add(lblEditTitle);
            pnlEditHead.Controls.Add(_badgeStatus);

            var pnlForm = new Panel { Dock = DockStyle.Fill, AutoScroll = true, Top = 45 };

            int curY = 10;
            var lblContest = new Label { Text = "Contest", Font = Theme.SmallBoldFont, ForeColor = Theme.TextSecondary, Top = curY, Left = 0, AutoSize = true };
            _cmbContest = new ComboBox { Top = curY + 20, Left = 0, Width = 460, DropDownStyle = ComboBoxStyle.DropDownList, Font = Theme.BodyFont };
            _cmbContest.Items.Add("All contests");
            foreach (var c in _dataService.GetContests())
            {
                _cmbContest.Items.Add(c.Name);
            }
            if (_cmbContest.Items.Count > 1) _cmbContest.SelectedIndex = 1;

            curY += 56;
            var lblAnnTitle = new Label { Text = "Announcement title", Font = Theme.SmallBoldFont, ForeColor = Theme.TextSecondary, Top = curY, Left = 0, AutoSize = true };
            _txtTitle = new TextBox { Top = curY + 20, Left = 0, Width = 460, Font = Theme.BodyFont, Text = "Venue updated for AIUB CodeSprint" };

            curY += 56;
            var lblMsg = new Label { Text = "Message", Font = Theme.SmallBoldFont, ForeColor = Theme.TextSecondary, Top = curY, Left = 0, AutoSize = true };
            _txtMessage = new TextBox
            {
                Multiline = true,
                ScrollBars = ScrollBars.Vertical,
                Top = curY + 20,
                Left = 0,
                Width = 460,
                Height = 150,
                Font = Theme.BodyFont,
                Text = "The contest will be held at Annex 7, Lab 4. Please arrive 20 minutes early and bring your student ID."
            };

            curY += 180;
            var lblPubDate = new Label { Text = "Publish date", Font = Theme.SmallBoldFont, ForeColor = Theme.TextSecondary, Top = curY, Left = 0, AutoSize = true };
            _dtpPublish = new DateTimePicker { Top = curY + 20, Left = 0, Width = 220, Font = Theme.BodyFont };

            _chkNotify = new CheckBox
            {
                Text = "Notify participants",
                Font = Theme.BodyBoldFont,
                ForeColor = Theme.Primary,
                Top = curY + 20,
                Left = 260,
                Checked = true,
                AutoSize = true
            };

            curY += 65;
            var btnDelete = new ModernButton { Text = "Delete", Top = curY, Left = 0, Width = 90, Height = 38, CustomBackColor = Theme.LiveText, CustomForeColor = Color.White };
            btnDelete.Click += BtnDelete_Click;

            var btnSaveDraft = new ModernButton { Text = "Save draft", Top = curY, Left = 220, Width = 110, Height = 38, CustomBackColor = Color.White, CustomForeColor = Theme.TextPrimary, BorderColor = Theme.BorderColor };
            btnSaveDraft.Click += (s, e) => SaveAnnouncement("Draft");

            var btnPublish = new ModernButton { Text = "Update & publish", Top = curY, Left = 340, Width = 120, Height = 38, CustomBackColor = Theme.Primary, CustomForeColor = Color.White };
            btnPublish.Click += (s, e) => SaveAnnouncement("Published");

            pnlForm.Controls.Add(lblContest);
            pnlForm.Controls.Add(_cmbContest);
            pnlForm.Controls.Add(lblAnnTitle);
            pnlForm.Controls.Add(_txtTitle);
            pnlForm.Controls.Add(lblMsg);
            pnlForm.Controls.Add(_txtMessage);
            pnlForm.Controls.Add(lblPubDate);
            pnlForm.Controls.Add(_dtpPublish);
            pnlForm.Controls.Add(_chkNotify);
            pnlForm.Controls.Add(btnDelete);
            pnlForm.Controls.Add(btnSaveDraft);
            pnlForm.Controls.Add(btnPublish);

            cardEditor.Controls.Add(pnlForm);
            cardEditor.Controls.Add(pnlEditHead);

            splitTwoCol.Controls.Add(cardList, 0, 0);
            splitTwoCol.Controls.Add(cardEditor, 1, 0);

            pnlContainer.Controls.Add(splitTwoCol);
            pnlContainer.Controls.Add(pnlHeader);

            Controls.Add(pnlContainer);

            LoadAnnouncementsList();
            var first = _dataService.GetAnnouncements().FirstOrDefault();
            PopulateEditor(first);
        }

        private void LoadAnnouncementsList()
        {
            _pnlAnnouncementsList.Controls.Clear();
            var items = _dataService.GetAnnouncements();

            foreach (var ann in items)
            {
                bool isSelected = _currentEditingAnnouncement != null && _currentEditingAnnouncement.AnId == ann.AnId;
                var card = new ModernCard
                {
                    Width = 330,
                    Height = 72,
                    Margin = new Padding(0, 0, 0, 8),
                    CardBackColor = isSelected ? Theme.PrimaryLight : Color.White,
                    BorderColor = isSelected ? Theme.Primary : Theme.BorderColor,
                    Cursor = Cursors.Hand,
                    Padding = new Padding(12)
                };

                var lblTitle = new Label
                {
                    Text = ann.Title,
                    Font = Theme.BodyBoldFont,
                    ForeColor = isSelected ? Theme.Primary : Theme.TextPrimary,
                    Top = 10,
                    Left = 12,
                    Width = 200,
                    AutoEllipsis = true
                };

                var lblContest = new Label
                {
                    Text = ann.ContestName,
                    Font = Theme.SmallFont,
                    ForeColor = Theme.TextMuted,
                    Top = 32,
                    Left = 12,
                    Width = 180,
                    AutoEllipsis = true
                };

                var badge = new StatusBadge
                {
                    Top = 18,
                    Left = 225,
                    Width = 85,
                    Height = 22
                };
                badge.SetStatus(ann.Status);

                card.Controls.Add(lblTitle);
                card.Controls.Add(lblContest);
                card.Controls.Add(badge);

                card.Click += (s, e) => PopulateEditor(ann);
                lblTitle.Click += (s, e) => PopulateEditor(ann);
                lblContest.Click += (s, e) => PopulateEditor(ann);

                _pnlAnnouncementsList.Controls.Add(card);
            }
        }

        private void PopulateEditor(Announcement? ann)
        {
            _currentEditingAnnouncement = ann;
            if (ann == null)
            {
                _badgeStatus.SetStatus("Draft");
                _cmbContest.SelectedIndex = 0;
                _txtTitle.Text = "";
                _txtMessage.Text = "";
                _dtpPublish.Value = DateTime.Now;
                _chkNotify.Checked = true;
                return;
            }

            _badgeStatus.SetStatus(ann.Status);
            int idx = _cmbContest.FindString(ann.ContestName);
            _cmbContest.SelectedIndex = idx >= 0 ? idx : 0;
            _txtTitle.Text = ann.Title;
            _txtMessage.Text = ann.Description;
            _dtpPublish.Value = ann.PublishDate;
            _chkNotify.Checked = ann.NotifyParticipants;

            LoadAnnouncementsList();
        }

        private void SaveAnnouncement(string status)
        {
            string title = _txtTitle.Text.Trim();
            string msg = _txtMessage.Text.Trim();

            if (string.IsNullOrWhiteSpace(title) || string.IsNullOrWhiteSpace(msg))
            {
                MessageBox.Show("Please fill in both title and message.", "Notice", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string contestName = _cmbContest.SelectedItem?.ToString() ?? "All contests";
            var contest = _dataService.GetContests().FirstOrDefault(c => c.Name == contestName);

            if (_currentEditingAnnouncement == null)
            {
                var newAnn = new Announcement
                {
                    Title = title,
                    Description = msg,
                    CoId = contest?.CoId ?? 0,
                    ContestName = contestName,
                    PublishDate = _dtpPublish.Value,
                    Status = status,
                    NotifyParticipants = _chkNotify.Checked
                };
                _dataService.AddAnnouncement(newAnn);
                _currentEditingAnnouncement = newAnn;
            }
            else
            {
                _currentEditingAnnouncement.Title = title;
                _currentEditingAnnouncement.Description = msg;
                _currentEditingAnnouncement.CoId = contest?.CoId ?? 0;
                _currentEditingAnnouncement.ContestName = contestName;
                _currentEditingAnnouncement.PublishDate = _dtpPublish.Value;
                _currentEditingAnnouncement.Status = status;
                _currentEditingAnnouncement.NotifyParticipants = _chkNotify.Checked;
                _dataService.UpdateAnnouncement(_currentEditingAnnouncement);
            }

            MessageBox.Show($"Announcement saved as {status}!", "Saved", MessageBoxButtons.OK, MessageBoxIcon.Information);
            LoadAnnouncementsList();
            PopulateEditor(_currentEditingAnnouncement);
        }

        private void BtnDelete_Click(object? sender, EventArgs e)
        {
            if (_currentEditingAnnouncement == null) return;

            if (MessageBox.Show("Delete this announcement?", "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                _dataService.DeleteAnnouncement(_currentEditingAnnouncement.AnId);
                _currentEditingAnnouncement = null;
                PopulateEditor(null);
                LoadAnnouncementsList();
            }
        }
    }
}
