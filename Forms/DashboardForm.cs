using System.Data;
using SchoolLibraryManager.Classes;
using SchoolLibraryManager.Database;

namespace SchoolLibraryManager.Forms;

public class DashboardForm : Form
{
    private readonly FlowLayoutPanel _cards = new();
    private readonly DataGridView _recentLoans = UiFactory.Grid();
    private readonly DataGridView _lateReturns = UiFactory.Grid();

    public DashboardForm()
    {
        BackColor = AppTheme.LightGray;
        BuildLayout();
        LoadDashboard();
    }

    private void BuildLayout()
    {
        _cards.Dock = DockStyle.Top;
        _cards.Height = 150;
        _cards.FlowDirection = FlowDirection.LeftToRight;
        _cards.WrapContents = false;
        _cards.BackColor = AppTheme.LightGray;
        Controls.Add(_cards);

        TableLayoutPanel tables = new()
        {
            Dock = DockStyle.Fill,
            ColumnCount = 2,
            RowCount = 1,
            Padding = new Padding(0, 18, 0, 0),
            BackColor = AppTheme.LightGray
        };
        tables.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 58));
        tables.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 42));
        Controls.Add(tables);

        tables.Controls.Add(CreateGridPanel("Recent Loans", _recentLoans), 0, 0);
        tables.Controls.Add(CreateGridPanel("Late Returns", _lateReturns), 1, 0);
    }

    private ModernPanel CreateGridPanel(string title, DataGridView grid)
    {
        ModernPanel panel = new() { Dock = DockStyle.Fill, Margin = new Padding(0, 0, 18, 0) };
        Label label = new()
        {
            Text = title,
            Dock = DockStyle.Top,
            Height = 36,
            Font = AppTheme.BodyBold(12f),
            ForeColor = AppTheme.TextDark
        };
        grid.Dock = DockStyle.Fill;
        panel.Controls.Add(grid);
        panel.Controls.Add(label);
        return panel;
    }

    private void LoadDashboard()
    {
        try
        {
            _cards.Controls.Clear();
            AddCard("BK", "Total Books", Count("SELECT ISNULL(SUM(Quantity),0) FROM Books"), "Books in inventory", AppTheme.LightBlue);
            AddCard("MB", "Total Members", Count("SELECT COUNT(*) FROM Members"), "Registered readers", AppTheme.Success);
            AddCard("LN", "Active Loans", Count("SELECT COUNT(*) FROM Loans WHERE LoanStatus='Borrowed'"), "Currently borrowed", AppTheme.Warning);
            AddCard("LT", "Late Returns", Count("SELECT COUNT(*) FROM Loans WHERE LoanStatus='Borrowed' AND ExpectedReturnDate < CAST(GETDATE() AS DATE)"), "Need follow-up", AppTheme.Danger);

            UiFactory.BindGrid(_recentLoans, DbConnection.GetDataTable("""
                SELECT TOP 20 l.LoanID, b.Title, m.FirstName + ' ' + m.LastName AS Member,
                       l.LoanDate, l.ExpectedReturnDate, l.LoanStatus
                FROM Loans l
                INNER JOIN Books b ON b.BookID = l.BookID
                INNER JOIN Members m ON m.MemberID = l.MemberID
                ORDER BY l.LoanID DESC
                """));
            UiFactory.BindGrid(_lateReturns, DbConnection.GetDataTable("""
                SELECT l.LoanID, b.Title, m.FirstName + ' ' + m.LastName AS Member,
                       l.ExpectedReturnDate, DATEDIFF(DAY, l.ExpectedReturnDate, GETDATE()) AS DaysLate
                FROM Loans l
                INNER JOIN Books b ON b.BookID = l.BookID
                INNER JOIN Members m ON m.MemberID = l.MemberID
                WHERE l.LoanStatus='Borrowed' AND l.ExpectedReturnDate < CAST(GETDATE() AS DATE)
                ORDER BY l.ExpectedReturnDate
                """));
        }
        catch (Exception ex)
        {
            MessageBox.Show("Dashboard error: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private static int Count(string sql) => Convert.ToInt32(DbConnection.Scalar(sql) ?? 0);

    private void AddCard(string icon, string title, int number, string description, Color color)
    {
        ModernPanel card = new()
        {
            Width = 235,
            Height = 126,
            Margin = new Padding(0, 4, 18, 10),
            Cursor = Cursors.Hand
        };
        card.MouseEnter += (_, _) => card.BackColor = Color.FromArgb(249, 250, 251);
        card.MouseLeave += (_, _) => card.BackColor = Color.White;

        Label iconLabel = new()
        {
            Text = icon,
            Font = AppTheme.BodyBold(12f),
            ForeColor = Color.White,
            BackColor = color,
            TextAlign = ContentAlignment.MiddleCenter,
            Location = new Point(18, 22),
            Size = new Size(46, 38)
        };
        card.Controls.Add(iconLabel);

        card.Controls.Add(new Label
        {
            Text = title,
            Font = AppTheme.BodyBold(10f),
            ForeColor = AppTheme.TextMuted,
            Location = new Point(78, 20),
            Size = new Size(130, 24)
        });
        card.Controls.Add(new Label
        {
            Text = number.ToString(),
            Font = AppTheme.TitleFont(24f),
            ForeColor = AppTheme.TextDark,
            Location = new Point(78, 44),
            Size = new Size(140, 42)
        });
        card.Controls.Add(new Label
        {
            Text = description,
            Font = AppTheme.BodyFont(9f),
            ForeColor = AppTheme.TextMuted,
            Location = new Point(18, 90),
            Size = new Size(190, 22)
        });
        _cards.Controls.Add(card);
    }
}
