using System;
using System.Drawing;
using System.Linq;
using System.Collections.Generic;
using System.Windows.Forms;
using CodeArena.Data;
using CodeArena.Models;
using CodeArena.UI.Common;

namespace CodeArena.UI.Forms
{
    public class LoginForm : Form
    {
        private readonly IDataService _dataService;
        private TextBox _txtEmail = null!;
        private TextBox _txtPassword = null!;
        private TextBox _txtName = null!;
        private TextBox _txtUniversity = null!;
        private TextBox _txtMobile = null!;
        private Label _lblTitle = null!;
        private Label _lblSubtitle = null!;
        private ModernButton _btnAction = null!;
        private Label _lblToggleMode = null!;
        private Panel _pnlRegisterFields = null!;
        private bool _isRegisterMode = false;

        public LoginForm()
        {
            _dataService = DataServiceFactory.GetService();
            InitializeComponent();
        }

        private void InitializeComponent()
        {
            Text = "CodeArena - Sign In";
            Size = new Size(1000, 680);
            StartPosition = FormStartPosition.CenterScreen;
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            BackColor = Theme.Background;

            // Split Container
            var splitPanel = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 2,
                RowCount = 1,
                BackColor = Theme.Background
            };
            splitPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 42f));
            splitPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 58f));

            var pnlLeft = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Theme.DarkNavbar,
                Padding = new Padding(48)
            };

            var pnlLeftContent = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.Transparent
            };

            // Logo
            var lblLogo = new Label
            {
                Text = "CodeArena",
                Font = new Font("Segoe UI", 16f, FontStyle.Bold),
                ForeColor = Color.White,
                Top = 10,
                Left = 0,
                AutoSize = true
            };

            // Tagline
            var lblTagline = new Label
            {
                Text = "Build boldly.\nCompete brilliantly.",
                Font = new Font("Segoe UI", 26f, FontStyle.Bold),
                ForeColor = Color.White,
                Top = 140,
                Left = 0,
                Width = 340,
                Height = 180
            };

            // Bottom quote box
            var pnlQuote = new ModernCard
            {
                Top = 440,
                Left = 0,
                Width = 330,
                Height = 90,
                CardBackColor = Color.FromArgb(30, 41, 59),
                BorderColor = Color.FromArgb(51, 65, 85)
            };

            var lblQuote = new Label
            {
                Text = "\"Focus on solving. We'll keep the contest organized.\"",
                Font = new Font("Segoe UI", 9f, FontStyle.Italic),
                ForeColor = Color.FromArgb(203, 213, 225),
                Dock = DockStyle.Fill
            };
            pnlQuote.Controls.Add(lblQuote);

            pnlLeftContent.Controls.Add(lblLogo);
            pnlLeftContent.Controls.Add(lblTagline);
            pnlLeftContent.Controls.Add(pnlQuote);
            pnlLeft.Controls.Add(pnlLeftContent);

            // 2. RIGHT AUTH FORM PANEL
            var pnlRight = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.White,
                Padding = new Padding(60, 50, 60, 40),
                AutoScroll = true
            };

            var pnlFormCenter = new Panel
            {
                Width = 440,
                Top = 20,
                Left = 60,
                Height = 600
            };

            _lblTitle = new Label
            {
                Text = "Welcome back",
                Font = new Font("Segoe UI", 20f, FontStyle.Bold),
                ForeColor = Theme.TextPrimary,
                Top = 10,
                Left = 0,
                AutoSize = true
            };

            _lblSubtitle = new Label
            {
                Text = "Sign in to continue to your contests",
                Font = Theme.BodyFont,
                ForeColor = Theme.TextSecondary,
                Top = 50,
                Left = 0,
                AutoSize = true
            };

            // Registration extra fields panel
            _pnlRegisterFields = new Panel
            {
                Top = 85,
                Left = 0,
                Width = 440,
                Height = 160,
                Visible = false
            };

            var lblName = new Label { Text = "Full Name", Font = Theme.BodyBoldFont, Top = 0, Left = 0, AutoSize = true };
            _txtName = new TextBox { Top = 22, Left = 0, Width = 430, Height = 32, Font = Theme.BodyFont };

            var lblUni = new Label { Text = "University", Font = Theme.BodyBoldFont, Top = 55, Left = 0, AutoSize = true };
            _txtUniversity = new TextBox { Top = 77, Left = 0, Width = 430, Height = 32, Font = Theme.BodyFont };

            var lblMob = new Label { Text = "Phone Number", Font = Theme.BodyBoldFont, Top = 110, Left = 0, AutoSize = true };
            _txtMobile = new TextBox { Top = 132, Left = 0, Width = 430, Height = 32, Font = Theme.BodyFont };

            _pnlRegisterFields.Controls.Add(lblName);
            _pnlRegisterFields.Controls.Add(_txtName);
            _pnlRegisterFields.Controls.Add(lblUni);
            _pnlRegisterFields.Controls.Add(_txtUniversity);
            _pnlRegisterFields.Controls.Add(lblMob);
            _pnlRegisterFields.Controls.Add(_txtMobile);

            // Email Field
            int baseTop = 85;
            var lblEmail = new Label { Text = "Email address", Font = Theme.BodyBoldFont, Top = baseTop, Left = 0, AutoSize = true };
            _txtEmail = new TextBox { Top = baseTop + 24, Left = 0, Width = 430, Height = 32, Font = Theme.BodyFont };

            // Password Field
            var lblPass = new Label { Text = "Password", Font = Theme.BodyBoldFont, Top = baseTop + 70, Left = 0, AutoSize = true };
            _txtPassword = new TextBox { Top = baseTop + 94, Left = 0, Width = 430, Height = 32, Font = Theme.BodyFont, UseSystemPasswordChar = true };

            var lblForgot = new Label
            {
                Text = "Forgot password?",
                Font = Theme.SmallFont,
                ForeColor = Theme.Primary,
                Top = baseTop + 130,
                Left = 320,
                Cursor = Cursors.Hand,
                AutoSize = true
            };

            // Action Button (Sign in / Register)
            _btnAction = new ModernButton
            {
                Text = "Sign in",
                Top = baseTop + 160,
                Left = 0,
                Width = 430,
                Height = 44,
                CustomBackColor = Theme.Primary,
                CustomForeColor = Color.White
            };
            _btnAction.Click += BtnAction_Click;

            // Toggle switch between login and register
            _lblToggleMode = new Label
            {
                Text = "Create new account",
                Font = Theme.BodyBoldFont,
                ForeColor = Theme.TextSecondary,
                Top = baseTop + 215,
                Left = 145,
                Cursor = Cursors.Hand,
                AutoSize = true
            };
            _lblToggleMode.Click += ToggleMode;

            pnlFormCenter.Controls.Add(_lblTitle);
            pnlFormCenter.Controls.Add(_lblSubtitle);
            pnlFormCenter.Controls.Add(_pnlRegisterFields);
            pnlFormCenter.Controls.Add(lblEmail);
            pnlFormCenter.Controls.Add(_txtEmail);
            pnlFormCenter.Controls.Add(lblPass);
            pnlFormCenter.Controls.Add(_txtPassword);
            pnlFormCenter.Controls.Add(lblForgot);
            pnlFormCenter.Controls.Add(_btnAction);
            pnlFormCenter.Controls.Add(_lblToggleMode);

            pnlRight.Controls.Add(pnlFormCenter);

            splitPanel.Controls.Add(pnlLeft, 0, 0);
            splitPanel.Controls.Add(pnlRight, 1, 0);

            Controls.Add(splitPanel);
        }

        private void ToggleMode(object? sender, EventArgs e)
        {
            _isRegisterMode = !_isRegisterMode;
            if (_isRegisterMode)
            {
                _txtName.Clear();
                _txtUniversity.Clear();
                _txtMobile.Clear();
                _txtEmail.Clear();
                _txtPassword.Clear();
                _lblTitle.Text = "Create account";
                _lblSubtitle.Text = "Register for competitive programming contests";
                _pnlRegisterFields.Visible = true;
                _btnAction.Text = "Create account";
                _lblToggleMode.Text = "Already have an account? Sign in";
                
                // Adjust positions
                _txtEmail.Top = 270;
                _pnlRegisterFields.Parent.Controls.OfType<Label>().First(l => l.Text == "Email address").Top = 246;
                _txtPassword.Top = 340;
                _pnlRegisterFields.Parent.Controls.OfType<Label>().First(l => l.Text == "Password").Top = 316;
                _btnAction.Top = 395;
                _lblToggleMode.Top = 450;
            }
            else
            {
                _lblTitle.Text = "Welcome back";
                _lblSubtitle.Text = "Sign in to continue to your contests";
                _pnlRegisterFields.Visible = false;
                _btnAction.Text = "Sign in";
                _lblToggleMode.Text = "Create new account";

                _txtEmail.Top = 109;
                _pnlRegisterFields.Parent.Controls.OfType<Label>().First(l => l.Text == "Email address").Top = 85;
                _txtPassword.Top = 179;
                _pnlRegisterFields.Parent.Controls.OfType<Label>().First(l => l.Text == "Password").Top = 155;
                _btnAction.Top = 245;
                _lblToggleMode.Top = 300;
            }
        }

        private void BtnAction_Click(object? sender, EventArgs e)
        {
            string email = _txtEmail.Text.Trim();
            string pass = _txtPassword.Text;

            if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(pass))
            {
                MessageBox.Show("Please provide both email and password.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (_isRegisterMode)
            {
                string name = _txtName.Text.Trim();
                string uni = _txtUniversity.Text.Trim();
                string mob = _txtMobile.Text.Trim();

                if (string.IsNullOrWhiteSpace(name))
                {
                    MessageBox.Show("Please provide your full name.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                var newPart = new Participant
                {
                    Name = name,
                    Email = email,
                    Password = pass,
                    University = string.IsNullOrWhiteSpace(uni) ? "AIUB" : uni,
                    Role = "Participant",
                    Status = "Active",
                    MobileNumbers = string.IsNullOrWhiteSpace(mob) ? new List<string>() : new List<string> { mob }
                };

                _dataService.AddParticipant(newPart);
                MessageBox.Show("Account successfully created! Please sign in to continue.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                ToggleMode(null, EventArgs.Empty);
            }
            else
            {
                var user = _dataService.Authenticate(email, pass);
                if (user != null)
                {
                    OpenMainApp();
                }
                else
                {
                    MessageBox.Show("Invalid email or password. Use admin@gmail.com with password 'admin123' for the administrator account.", "Authentication Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void OpenMainApp()
        {
            Hide();
            var mainForm = new MainForm();
            bool loggingOut = false;
            mainForm.LogoutRequested += (s, e) =>
            {
                loggingOut = true;
                Show();
            };
            mainForm.FormClosed += (s, e) =>
            {
                if (!loggingOut)
                {
                    Close();
                }
            };
            mainForm.Show();
        }
    }
}
