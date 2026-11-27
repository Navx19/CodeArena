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
    /// <summary>
    /// Screen 6: User Management matching Figma design (PDF page 11).
    /// </summary>
    public class UserManagementControl : UserControl
    {
        private readonly IDataService _dataService;
        private TextBox _txtSearch = null!;
        private ComboBox _cmbRoleFilter = null!;
        private FlowLayoutPanel _pnlUserRows = null!;

        // Edit form controls
        private Label _lblEditId = null!;
        private TextBox _txtEditName = null!;
        private TextBox _txtEditEmail = null!;
        private TextBox _txtEditUni = null!;
        private ComboBox _cmbEditRole = null!;
        private TextBox _txtEditPhone = null!;
        private Button _btnStatusActive = null!;
        private Button _btnStatusBlocked = null!;
        private string _selectedStatus = "Active";
        private Participant? _currentUserEditing;

        public UserManagementControl()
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
                Text = "User management",
                Font = Theme.TitleFont,
                ForeColor = Theme.TextPrimary,
                Top = 0,
                Left = 0,
                AutoSize = true
            };

            var lblSubtitle = new Label
            {
                Text = "Create, view, update, or remove participant and organizer accounts.",
                Font = Theme.BodyFont,
                ForeColor = Theme.TextSecondary,
                Top = 38,
                Left = 0,
                AutoSize = true
            };

            var btnAddUser = new ModernButton
            {
                Text = "+ Add user",
                Top = 10,
                Left = 740,
                Width = 130,
                Height = 40,
                CustomBackColor = Theme.Primary,
                CustomForeColor = Color.White
            };
            btnAddUser.Click += BtnAddUser_Click;

            pnlHeader.Controls.Add(lblTitle);
            pnlHeader.Controls.Add(lblSubtitle);
            pnlHeader.Controls.Add(btnAddUser);

            // 2. SEARCH & ROLE FILTER BAR
            var pnlFilters = new Panel
            {
                Dock = DockStyle.Top,
                Height = 50,
                BackColor = Color.Transparent,
                Margin = new Padding(0, 0, 0, 16)
            };

            _txtSearch = new TextBox
            {
                Top = 6,
                Left = 0,
                Width = 360,
                Font = Theme.BodyFont,
                PlaceholderText = "Search by name, email, or university..."
            };
            _txtSearch.TextChanged += (s, e) => LoadUsersList();

            _cmbRoleFilter = new ComboBox
            {
                Top = 6,
                Left = 450,
                Width = 140,
                DropDownStyle = ComboBoxStyle.DropDownList,
                Font = Theme.BodyFont
            };
            _cmbRoleFilter.Items.AddRange(new object[] { "All roles", "Participant", "Organizer", "Admin" });
            _cmbRoleFilter.SelectedIndex = 0;
            _cmbRoleFilter.SelectedIndexChanged += (s, e) => LoadUsersList();

            pnlFilters.Controls.Add(_txtSearch);
            pnlFilters.Controls.Add(_cmbRoleFilter);

            // 3. TWO COLUMNS: USER TABLE (LEFT) & UPDATE USER FORM (RIGHT)
            var splitTwoCol = new TableLayoutPanel
            {
                Dock = DockStyle.Top,
                Height = 550,
                ColumnCount = 2,
                RowCount = 1,
                BackColor = Color.Transparent
            };
            splitTwoCol.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 65f)); // User List
            splitTwoCol.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 35f)); // Update Form

            // --- LEFT: USER TABLE CARD ---
            var cardUserTable = new ModernCard
            {
                Dock = DockStyle.Fill,
                Padding = new Padding(0),
                Margin = new Padding(0, 0, 16, 0)
            };

            var pnlColHead = new Panel
            {
                Dock = DockStyle.Top,
                Height = 40,
                BackColor = Color.FromArgb(248, 250, 252),
                Padding = new Padding(16, 0, 16, 0)
            };

            AddHead(pnlColHead, "User", 16, 180);
            AddHead(pnlColHead, "University", 200, 100);
            AddHead(pnlColHead, "Role", 310, 80);
            AddHead(pnlColHead, "Status", 400, 70);
            AddHead(pnlColHead, "Actions", 475, 75);

            _pnlUserRows = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                FlowDirection = FlowDirection.TopDown,
                WrapContents = false,
                AutoScroll = true
            };

            cardUserTable.Controls.Add(_pnlUserRows);
            cardUserTable.Controls.Add(pnlColHead);

            // --- RIGHT: UPDATE USER CARD ---
            var cardUpdateForm = new ModernCard
            {
                Dock = DockStyle.Fill,
                Padding = new Padding(20)
            };

            var pnlFormHead = new Panel { Dock = DockStyle.Top, Height = 40 };
            var lblFormTitle = new Label { Text = "Update user", Font = Theme.SubtitleFont, ForeColor = Theme.TextPrimary, Top = 4, Left = 0, AutoSize = true };
            _lblEditId = new Label { Text = "P-1001", Font = Theme.SmallBoldFont, ForeColor = Theme.Primary, Top = 8, Left = 200, AutoSize = true };
            pnlFormHead.Controls.Add(lblFormTitle);
            pnlFormHead.Controls.Add(_lblEditId);

            var pnlFields = new Panel { Dock = DockStyle.Fill, AutoScroll = true, Top = 45 };

            int curY = 10;
            var lblName = new Label { Text = "Full name", Font = Theme.SmallBoldFont, ForeColor = Theme.TextSecondary, Top = curY, Left = 0, AutoSize = true };
            _txtEditName = new TextBox { Top = curY + 20, Left = 0, Width = 250, Font = Theme.BodyFont };

            curY += 55;
            var lblEmail = new Label { Text = "Email", Font = Theme.SmallBoldFont, ForeColor = Theme.TextSecondary, Top = curY, Left = 0, AutoSize = true };
            _txtEditEmail = new TextBox { Top = curY + 20, Left = 0, Width = 250, Font = Theme.BodyFont };

            curY += 55;
            var lblUni = new Label { Text = "University", Font = Theme.SmallBoldFont, ForeColor = Theme.TextSecondary, Top = curY, Left = 0, AutoSize = true };
            _txtEditUni = new TextBox { Top = curY + 20, Left = 0, Width = 120, Font = Theme.BodyFont };

            var lblRole = new Label { Text = "Role", Font = Theme.SmallBoldFont, ForeColor = Theme.TextSecondary, Top = curY, Left = 135, AutoSize = true };
            _cmbEditRole = new ComboBox { Top = curY + 20, Left = 135, Width = 115, DropDownStyle = ComboBoxStyle.DropDownList, Font = Theme.BodyFont };
            _cmbEditRole.Items.AddRange(new object[] { "Participant", "Organizer", "Admin" });

            curY += 55;
            var lblPhone = new Label { Text = "Phone number", Font = Theme.SmallBoldFont, ForeColor = Theme.TextSecondary, Top = curY, Left = 0, AutoSize = true };
            _txtEditPhone = new TextBox { Top = curY + 20, Left = 0, Width = 250, Font = Theme.BodyFont };

            curY += 55;
            var lblStatus = new Label { Text = "Account status", Font = Theme.SmallBoldFont, ForeColor = Theme.TextSecondary, Top = curY, Left = 0, AutoSize = true };
            _btnStatusActive = new Button { Text = "Active", Top = curY + 20, Left = 0, Width = 80, Height = 28, FlatStyle = FlatStyle.Flat, Font = Theme.SmallBoldFont };
            _btnStatusBlocked = new Button { Text = "Blocked", Top = curY + 20, Left = 90, Width = 80, Height = 28, FlatStyle = FlatStyle.Flat, Font = Theme.SmallBoldFont };
            UpdateStatusButtons("Active");

            _btnStatusActive.Click += (s, e) => UpdateStatusButtons("Active");
            _btnStatusBlocked.Click += (s, e) => UpdateStatusButtons("Blocked");

            curY += 60;
            var btnSave = new ModernButton { Text = "Save changes", Top = curY, Left = 0, Width = 160, Height = 36, CustomBackColor = Theme.Primary, CustomForeColor = Color.White };
            btnSave.Click += BtnSave_Click;

            var btnReset = new ModernButton { Text = "Reset", Top = curY, Left = 170, Width = 80, Height = 36, CustomBackColor = Color.White, CustomForeColor = Theme.TextPrimary, BorderColor = Theme.BorderColor };
            btnReset.Click += (s, e) => PopulateEditForm(_currentUserEditing);

            curY += 46;
            var btnDelete = new ModernButton { Text = "Delete user", Top = curY, Left = 0, Width = 250, Height = 36, CustomBackColor = Theme.LiveText, CustomForeColor = Color.White };
            btnDelete.Click += BtnDelete_Click;

            pnlFields.Controls.Add(lblName);
            pnlFields.Controls.Add(_txtEditName);
            pnlFields.Controls.Add(lblEmail);
            pnlFields.Controls.Add(_txtEditEmail);
            pnlFields.Controls.Add(lblUni);
            pnlFields.Controls.Add(_txtEditUni);
            pnlFields.Controls.Add(lblRole);
            pnlFields.Controls.Add(_cmbEditRole);
            pnlFields.Controls.Add(lblPhone);
            pnlFields.Controls.Add(_txtEditPhone);
            pnlFields.Controls.Add(lblStatus);
            pnlFields.Controls.Add(_btnStatusActive);
            pnlFields.Controls.Add(_btnStatusBlocked);
            pnlFields.Controls.Add(btnSave);
            pnlFields.Controls.Add(btnReset);
            pnlFields.Controls.Add(btnDelete);

            cardUpdateForm.Controls.Add(pnlFields);
            cardUpdateForm.Controls.Add(pnlFormHead);

            splitTwoCol.Controls.Add(cardUserTable, 0, 0);
            splitTwoCol.Controls.Add(cardUpdateForm, 1, 0);

            pnlContainer.Controls.Add(splitTwoCol);
            pnlContainer.Controls.Add(pnlFilters);
            pnlContainer.Controls.Add(pnlHeader);

            Controls.Add(pnlContainer);

            LoadUsersList();
            var firstUser = _dataService.GetParticipants().FirstOrDefault(p => p.Name.Contains("Naiyer")) ?? _dataService.GetParticipants().FirstOrDefault();
            PopulateEditForm(firstUser);
        }

        private void AddHead(Panel parent, string text, int left, int width)
        {
            var lbl = new Label
            {
                Text = text,
                Font = Theme.SmallBoldFont,
                ForeColor = Theme.TextMuted,
                Top = 12,
                Left = left,
                Width = width,
                TextAlign = ContentAlignment.MiddleLeft
            };
            parent.Controls.Add(lbl);
        }

        private void UpdateStatusButtons(string status)
        {
            _selectedStatus = status;
            if (status == "Active")
            {
                _btnStatusActive.BackColor = Theme.SuccessBg;
                _btnStatusActive.ForeColor = Theme.SuccessText;
                _btnStatusBlocked.BackColor = Color.FromArgb(241, 245, 249);
                _btnStatusBlocked.ForeColor = Theme.TextSecondary;
            }
            else
            {
                _btnStatusActive.BackColor = Color.FromArgb(241, 245, 249);
                _btnStatusActive.ForeColor = Theme.TextSecondary;
                _btnStatusBlocked.BackColor = Theme.LiveBg;
                _btnStatusBlocked.ForeColor = Theme.LiveText;
            }
        }

        private void LoadUsersList()
        {
            _pnlUserRows.Controls.Clear();
            var users = _dataService.GetParticipants();

            string search = _txtSearch.Text.Trim().ToLowerInvariant();
            if (!string.IsNullOrEmpty(search))
            {
                users = users.Where(u => u.Name.ToLowerInvariant().Contains(search) ||
                                         u.Email.ToLowerInvariant().Contains(search) ||
                                         u.University.ToLowerInvariant().Contains(search)).ToList();
            }

            string role = _cmbRoleFilter.SelectedItem?.ToString() ?? "All roles";
            if (role != "All roles")
            {
                users = users.Where(u => u.Role.Equals(role, StringComparison.OrdinalIgnoreCase)).ToList();
            }

            foreach (var user in users)
            {
                var row = new Panel
                {
                    Width = 555,
                    Height = 56,
                    BackColor = Color.White,
                    Margin = new Padding(0),
                    Cursor = Cursors.Hand
                };

                var avatar = new AvatarControl
                {
                    Initials = user.Initials,
                    Top = 11,
                    Left = 16,
                    AvatarBackColor = Color.FromArgb(238, 242, 255),
                    AvatarTextColor = Theme.Primary
                };

                var lblName = new Label
                {
                    Text = user.Name,
                    Font = Theme.BodyBoldFont,
                    ForeColor = Theme.TextPrimary,
                    Top = 10,
                    Left = 56,
                    Width = 140,
                    AutoEllipsis = true
                };

                var lblEmail = new Label
                {
                    Text = user.Email,
                    Font = Theme.SmallFont,
                    ForeColor = Theme.TextMuted,
                    Top = 30,
                    Left = 56,
                    Width = 140,
                    AutoEllipsis = true
                };

                var lblUni = new Label
                {
                    Text = user.University,
                    Font = Theme.BodyFont,
                    ForeColor = Theme.TextSecondary,
                    Top = 18,
                    Left = 200,
                    Width = 95
                };

                var badgeRole = new StatusBadge
                {
                    Top = 16,
                    Left = 305,
                    Width = 80,
                    Height = 22
                };
                badgeRole.SetStatus(user.Role);

                var badgeStatus = new StatusBadge
                {
                    Top = 16,
                    Left = 395,
                    Width = 65,
                    Height = 22
                };
                badgeStatus.SetStatus(user.Status);

                var lblEdit = new Label
                {
                    Text = "Edit",
                    Font = Theme.SmallBoldFont,
                    ForeColor = Theme.Primary,
                    Top = 18,
                    Left = 475,
                    Cursor = Cursors.Hand,
                    AutoSize = true
                };
                lblEdit.Click += (s, e) => PopulateEditForm(user);

                var lblDelete = new Label
                {
                    Text = "Delete",
                    Font = Theme.SmallBoldFont,
                    ForeColor = Theme.LiveText,
                    Top = 18,
                    Left = 510,
                    Cursor = Cursors.Hand,
                    AutoSize = true
                };
                lblDelete.Click += (s, e) =>
                {
                    if (MessageBox.Show($"Are you sure you want to delete {user.Name}?", "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                    {
                        _dataService.DeleteParticipant(user.PId);
                        LoadUsersList();
                    }
                };

                row.Click += (s, e) => PopulateEditForm(user);
                lblName.Click += (s, e) => PopulateEditForm(user);
                lblEmail.Click += (s, e) => PopulateEditForm(user);
                lblUni.Click += (s, e) => PopulateEditForm(user);

                var sep = new Panel { Dock = DockStyle.Bottom, Height = 1, BackColor = Theme.BorderColor };

                row.Controls.Add(avatar);
                row.Controls.Add(lblName);
                row.Controls.Add(lblEmail);
                row.Controls.Add(lblUni);
                row.Controls.Add(badgeRole);
                row.Controls.Add(badgeStatus);
                row.Controls.Add(lblEdit);
                row.Controls.Add(lblDelete);
                row.Controls.Add(sep);

                _pnlUserRows.Controls.Add(row);
            }
        }

        private void PopulateEditForm(Participant? user)
        {
            _currentUserEditing = user;
            if (user == null)
            {
                _lblEditId.Text = "New";
                _txtEditName.Text = "";
                _txtEditEmail.Text = "";
                _txtEditUni.Text = "";
                _cmbEditRole.SelectedIndex = 0;
                _txtEditPhone.Text = "";
                UpdateStatusButtons("Active");
                return;
            }

            _lblEditId.Text = $"P-{user.PId + 1000}";
            _txtEditName.Text = user.Name;
            _txtEditEmail.Text = user.Email;
            _txtEditUni.Text = user.University;
            _cmbEditRole.SelectedItem = user.Role;
            if (_cmbEditRole.SelectedIndex == -1) _cmbEditRole.SelectedIndex = 0;
            _txtEditPhone.Text = user.PrimaryMobile;
            UpdateStatusButtons(user.Status);
        }

        private void BtnSave_Click(object? sender, EventArgs e)
        {
            if (_currentUserEditing == null)
            {
                // Create new user
                var newUser = new Participant
                {
                    Name = _txtEditName.Text.Trim(),
                    Email = _txtEditEmail.Text.Trim(),
                    University = _txtEditUni.Text.Trim(),
                    Role = _cmbEditRole.SelectedItem?.ToString() ?? "Participant",
                    Status = _selectedStatus,
                    Password = "123",
                    MobileNumbers = new List<string> { _txtEditPhone.Text.Trim() }
                };
                _dataService.AddParticipant(newUser);
                _currentUserEditing = newUser;
                MessageBox.Show("New user added successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                _currentUserEditing.Name = _txtEditName.Text.Trim();
                _currentUserEditing.Email = _txtEditEmail.Text.Trim();
                _currentUserEditing.University = _txtEditUni.Text.Trim();
                _currentUserEditing.Role = _cmbEditRole.SelectedItem?.ToString() ?? "Participant";
                _currentUserEditing.Status = _selectedStatus;
                _currentUserEditing.MobileNumbers = new List<string> { _txtEditPhone.Text.Trim() };

                _dataService.UpdateParticipant(_currentUserEditing);
                MessageBox.Show("User changes saved successfully!", "Saved", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }

            LoadUsersList();
        }

        private void BtnDelete_Click(object? sender, EventArgs e)
        {
            if (_currentUserEditing == null) return;

            if (MessageBox.Show($"Delete user {_currentUserEditing.Name}?", "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
            {
                _dataService.DeleteParticipant(_currentUserEditing.PId);
                _currentUserEditing = null;
                PopulateEditForm(null);
                LoadUsersList();
            }
        }

        private void BtnAddUser_Click(object? sender, EventArgs e)
        {
            PopulateEditForm(null);
            _txtEditName.Focus();
        }
    }
}
