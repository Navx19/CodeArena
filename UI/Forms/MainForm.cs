using System;
using System.Drawing;
using System.Windows.Forms;
using CodeArena.Data;
using CodeArena.Models;
using CodeArena.UI.Common;
using CodeArena.UI.Controls;

namespace CodeArena.UI.Forms
{
    public class MainForm : Form
    {
        private readonly IDataService _dataService;
        private Panel _pnlNavbar = null!;
        private Panel _pnlNavbarActions = null!;
        private Panel _pnlContentHost = null!;
        private Label _lblNavDashboard = null!;
        private Label _lblNavContests = null!;
        private Label _lblNavLeaderboard = null!;
        private Label _lblNavUsers = null!;
        private Label _lblNavAnnouncements = null!;
        private AvatarControl _avatarUser = null!;
        private Button _btnLogout = null!;

        public event EventHandler? LogoutRequested;

        private bool _isAdminMode = false;
        private string _activeTab = "Dashboard";

        public MainForm()
        {
            _dataService = DataServiceFactory.GetService();
            _isAdminMode = (_dataService.CurrentUser?.Role == "Admin" || _dataService.CurrentUser?.Role == "Organizer");
            InitializeComponent();
        }

        private void InitializeComponent()
        {
            Text = "CodeArena";
            Size = new Size(1200, 780);
            MinimumSize = new Size(1000, 680);
            StartPosition = FormStartPosition.CenterScreen;
            BackColor = Theme.Background;

            // Main Content Host
            _pnlContentHost = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Theme.Background
            };

            // Top Navbar
            _pnlNavbar = new Panel
            {
                Dock = DockStyle.Top,
                Height = 60,
                Padding = new Padding(24, 0, 24, 0)
            };

            BuildNavbar();

            Controls.Add(_pnlContentHost);
            Controls.Add(_pnlNavbar);

            NavigateTo("Dashboard", null);
        }

        private void BuildNavbar()
        {
            _pnlNavbar.Controls.Clear();
            _pnlNavbar.BackColor = _isAdminMode ? Theme.DarkNavbar : Color.White;

            var curUser = _dataService.CurrentUser ?? new Participant { Name = "Naiyer", Role = "Participant" };

            // Left: Logo
            var lblLogo = new Label
            {
                Text = _isAdminMode ? "CodeArena Admin" : "CodeArena",
                Font = new Font("Segoe UI", 13f, FontStyle.Bold),
                ForeColor = _isAdminMode ? Color.White : Theme.Primary,
                Top = 16,
                Left = 24,
                AutoSize = true,
                Cursor = Cursors.Hand
            };
            lblLogo.Click += (s, e) => NavigateTo("Dashboard", null);
            _pnlNavbar.Controls.Add(lblLogo);

            int navX = lblLogo.Right + 80;

            // Nav Tabs
            _lblNavDashboard = CreateNavTab("Dashboard", navX, () => NavigateTo("Dashboard", null));
            navX += 100;
            _pnlNavbar.Controls.Add(_lblNavDashboard);

            if (!_isAdminMode)
            {
                _lblNavContests = CreateNavTab("Contests", navX, () => NavigateTo("Contests", null));
                navX += 90;
                _lblNavLeaderboard = CreateNavTab("Leaderboard", navX, () => NavigateTo("Leaderboard", null));
                navX += 110;

                _pnlNavbar.Controls.Add(_lblNavContests);
                _pnlNavbar.Controls.Add(_lblNavLeaderboard);
            }
            else
            {
                _lblNavUsers = CreateNavTab("Users", navX, () => NavigateTo("Users", null));
                navX += 80;
                _lblNavAnnouncements = CreateNavTab("Announcements", navX, () => NavigateTo("Announcements", null));
                navX += 140;

                _pnlNavbar.Controls.Add(_lblNavUsers);
                _pnlNavbar.Controls.Add(_lblNavAnnouncements);
            }

     
            _pnlNavbarActions = new Panel
            {
                Dock = DockStyle.Right,
                Width = 410,
                Height = 60,
                BackColor = Color.Transparent
            };

            _avatarUser = new AvatarControl
            {
                Initials = _isAdminMode ? "AD" : curUser.Initials,
                Top = 13,
                Left = 370,
                AvatarBackColor = _isAdminMode ? Color.FromArgb(30, 41, 59) : Theme.PrimaryLight,
                AvatarTextColor = _isAdminMode ? Color.White : Theme.Primary
            };

            _btnLogout = new Button
            {
                Text = "Logout",
                Font = Theme.SmallBoldFont,
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(254, 226, 226),
                ForeColor = Color.FromArgb(185, 28, 28),
                Top = 14,
                Left = 245,
                Width = 100,
                Height = 32,
                Cursor = Cursors.Hand
            };
            _btnLogout.FlatAppearance.BorderSize = 0;
            _btnLogout.Click += LogoutButton_Click;

            _pnlNavbarActions.Controls.Add(_btnLogout);
            _pnlNavbarActions.Controls.Add(_avatarUser);
            _pnlNavbar.Controls.Add(_pnlNavbarActions);

            UpdateTabHighlight();
        }

        private void LogoutButton_Click(object? sender, EventArgs e)
        {
            var result = MessageBox.Show(
                "Are you sure you want to log out?",
                "Confirm logout",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                _dataService.CurrentUser = new Participant();
                LogoutRequested?.Invoke(this, EventArgs.Empty);
                Close();
            }
        }

        private Label CreateNavTab(string title, int left, Action onClick)
        {
            var lbl = new Label
            {
                Text = title,
                Font = Theme.BodyBoldFont,
                ForeColor = _isAdminMode ? Color.FromArgb(203, 213, 225) : Theme.TextSecondary,
                Top = 18,
                Left = left,
                AutoSize = true,
                Cursor = Cursors.Hand
            };
            lbl.Click += (s, e) =>
            {
                _activeTab = title;
                onClick();
                UpdateTabHighlight();
            };
            return lbl;
        }

        private void UpdateTabHighlight()
        {
            Color activeColor = _isAdminMode ? Color.White : Theme.Primary;
            Color inactiveColor = _isAdminMode ? Color.FromArgb(148, 163, 184) : Theme.TextSecondary;

            if (_lblNavDashboard != null) _lblNavDashboard.ForeColor = _activeTab == "Dashboard" ? activeColor : inactiveColor;
            if (_lblNavContests != null) _lblNavContests.ForeColor = _activeTab == "Contests" ? activeColor : inactiveColor;
            if (_lblNavLeaderboard != null) _lblNavLeaderboard.ForeColor = _activeTab == "Leaderboard" ? activeColor : inactiveColor;
            if (_lblNavUsers != null) _lblNavUsers.ForeColor = _activeTab == "Users" ? activeColor : inactiveColor;
            if (_lblNavAnnouncements != null) _lblNavAnnouncements.ForeColor = _activeTab == "Announcements" ? activeColor : inactiveColor;
        }

        public void NavigateTo(string screen, object? param)
        {
            _activeTab = screen;
            UpdateTabHighlight();

            _pnlContentHost.Controls.Clear();

            UserControl? control = screen switch
            {
                "Dashboard" => _isAdminMode
                    ? new AdminDashboardControl(NavigateTo)
                    : new ParticipantDashboardControl(NavigateTo),
                "Contests" => _isAdminMode
                    ? new ContestCreationControl(NavigateTo)
                    : new ContestWorkspaceControl(param is int cid ? cid : 1),
                "ContestWorkspace" => new ContestWorkspaceControl(param is int cid2 ? cid2 : 1),
                "ContestCreation" => new ContestCreationControl(NavigateTo),
                "Leaderboard" => new LeaderboardControl(),
                "Users" => new UserManagementControl(),
                "Announcements" => new AnnouncementManagementControl(),
                _ => new ParticipantDashboardControl(NavigateTo)
            };

            control.Dock = DockStyle.Fill;
            _pnlContentHost.Controls.Add(control);
        }
    }
}
