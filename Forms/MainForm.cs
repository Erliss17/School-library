using SchoolLibraryManager.Classes;
using SchoolLibraryManager.Models;

namespace SchoolLibraryManager.Forms;

public class MainForm : Form
{
    private readonly Panel _sidebar = new();
    private readonly Panel _content = new();
    private readonly Label _title = new();
    private readonly Label _userLabel = new();
    private readonly Label _clockLabel = new();
    private readonly System.Windows.Forms.Timer _clock = new();
    private Button? _activeButton;

    public MainForm()
    {
        Text = "School Library Manager";
        StartPosition = FormStartPosition.CenterScreen;
        WindowState = FormWindowState.Maximized;
        MinimumSize = new Size(1180, 720);
        BackColor = AppTheme.LightGray;
        Font = AppTheme.BodyFont();

        BuildSidebar();
        BuildHeader();
        BuildContentHost();
        ShowModule("Dashboard", new DashboardForm());

        _clock.Interval = 1000;
        _clock.Tick += (_, _) => _clockLabel.Text = DateTime.Now.ToString("dddd, dd MMM yyyy  HH:mm:ss");
        _clock.Start();
    }

    private void BuildSidebar()
    {
        _sidebar.Dock = DockStyle.Left;
        _sidebar.Width = 240;
        _sidebar.BackColor = AppTheme.DarkBlue;
        Controls.Add(_sidebar);

        Label logo = new()
        {
            Text = "SLM",
            Font = AppTheme.TitleFont(24f),
            ForeColor = Color.White,
            TextAlign = ContentAlignment.MiddleCenter,
            Location = new Point(24, 24),
            Size = new Size(64, 64),
            BackColor = AppTheme.LightBlue
        };
        _sidebar.Controls.Add(logo);

        Label appName = new()
        {
            Text = "School Library\nManager",
            Font = AppTheme.BodyBold(12f),
            ForeColor = Color.White,
            Location = new Point(96, 28),
            Size = new Size(128, 56)
        };
        _sidebar.Controls.Add(appName);

        int y = 130;
        AddNav("DB", "Dashboard", y, () => ShowModule("Dashboard", new DashboardForm())); y += 54;
        AddNav("BK", "Books", y, () => ShowModule("Books", new BooksForm())); y += 54;
        AddNav("MB", "Members", y, () => ShowModule("Members", new MembersForm())); y += 54;
        AddNav("LN", "Loans", y, () => ShowModule("Loans", new LoansForm())); y += 54;
        AddNav("RT", "Returns", y, () => ShowModule("Returns", new ReturnsForm())); y += 54;
        AddNav("RP", "Reports", y, () => ShowModule("Reports", new ReportsForm()));

        Button logout = CreateNavButton("LO", "Logout", Height - 90);
        logout.Anchor = AnchorStyles.Left | AnchorStyles.Bottom;
        logout.Click += (_, _) =>
        {
            UserSession.Clear();
            Hide();
            new LoginForm().Show();
        };
        _sidebar.Controls.Add(logout);
    }

    private void AddNav(string icon, string text, int y, Action action)
    {
        Button button = CreateNavButton(icon, text, y);
        button.Click += (_, _) =>
        {
            _activeButton = button;
            RefreshNav(button);
            action();
        };
        _sidebar.Controls.Add(button);
        if (text == "Dashboard")
        {
            _activeButton = button;
            RefreshNav(button);
        }
    }

    private Button CreateNavButton(string icon, string text, int y)
    {
        Button button = new()
        {
            Text = $"{icon}    {text}",
            TextAlign = ContentAlignment.MiddleLeft,
            Location = new Point(16, y),
            Size = new Size(208, 42),
            FlatStyle = FlatStyle.Flat,
            ForeColor = Color.FromArgb(219, 234, 254),
            Font = AppTheme.BodyBold(10.5f),
            BackColor = AppTheme.DarkBlue,
            Cursor = Cursors.Hand
        };
        button.FlatAppearance.BorderSize = 0;
        button.MouseEnter += (_, _) => { if (button != _activeButton) button.BackColor = Color.FromArgb(37, 73, 116); };
        button.MouseLeave += (_, _) => { if (button != _activeButton) button.BackColor = AppTheme.DarkBlue; };
        return button;
    }

    private void RefreshNav(Button active)
    {
        foreach (Control control in _sidebar.Controls)
        {
            if (control is Button button)
            {
                button.BackColor = button == active ? AppTheme.LightBlue : AppTheme.DarkBlue;
                button.ForeColor = Color.White;
            }
        }
    }

    private void BuildHeader()
    {
        Panel header = new()
        {
            Dock = DockStyle.Top,
            Height = 86,
            BackColor = Color.White,
            Padding = new Padding(28, 16, 32, 12)
        };
        Controls.Add(header);

        _title.Text = "Dashboard";
        _title.Font = AppTheme.TitleFont(20f);
        _title.ForeColor = AppTheme.TextDark;
        _title.Location = new Point(28, 18);
        _title.Size = new Size(360, 34);
        header.Controls.Add(_title);

        Label notification = new()
        {
            Text = "!",
            Font = AppTheme.BodyBold(12f),
            ForeColor = Color.White,
            BackColor = AppTheme.Warning,
            TextAlign = ContentAlignment.MiddleCenter,
            Anchor = AnchorStyles.Top | AnchorStyles.Right,
            Location = new Point(Width - 420, 24),
            Size = new Size(30, 30)
        };
        header.Controls.Add(notification);

        _userLabel.Text = $"{UserSession.FullName} ({UserSession.Role})";
        _userLabel.Font = AppTheme.BodyBold();
        _userLabel.ForeColor = AppTheme.TextDark;
        _userLabel.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        _userLabel.Location = new Point(Width - 380, 18);
        _userLabel.Size = new Size(300, 24);
        header.Controls.Add(_userLabel);

        _clockLabel.Font = AppTheme.BodyFont(9f);
        _clockLabel.ForeColor = AppTheme.TextMuted;
        _clockLabel.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        _clockLabel.Location = new Point(Width - 380, 44);
        _clockLabel.Size = new Size(300, 22);
        header.Controls.Add(_clockLabel);
    }

    private void BuildContentHost()
    {
        _content.Dock = DockStyle.Fill;
        _content.Padding = new Padding(24);
        _content.BackColor = AppTheme.LightGray;
        Controls.Add(_content);
        _sidebar.BringToFront();
    }

    private void ShowModule(string title, Form module)
    {
        _title.Text = title;
        _content.Controls.Clear();
        module.TopLevel = false;
        module.FormBorderStyle = FormBorderStyle.None;
        module.Dock = DockStyle.Fill;
        _content.Controls.Add(module);
        module.Show();
    }
}
