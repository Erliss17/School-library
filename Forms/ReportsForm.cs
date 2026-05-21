using System.Data.SqlClient;
using SchoolLibraryManager.Classes;
using SchoolLibraryManager.Database;

namespace SchoolLibraryManager.Forms;

public class ReportsForm : Form
{
    private readonly DataGridView _grid = UiFactory.Grid();
    private readonly ComboBox _reportType = UiFactory.ComboBox(20, 18, 240);
    private readonly TextBox _search = UiFactory.TextBox(278, 18, 300);

    public ReportsForm()
    {
        BackColor = AppTheme.LightGray;
        BuildLayout();
        LoadReport();
    }

    private void BuildLayout()
    {
        ModernPanel toolbar = new() { Dock = DockStyle.Top, Height = 86, Margin = new Padding(0, 0, 0, 18) };
        Controls.Add(toolbar);
        _reportType.Items.AddRange(["All Loans", "Late Returns", "Available Books", "Members with Loans"]);
        _reportType.SelectedIndex = 0;
        _reportType.SelectedIndexChanged += (_, _) => LoadReport();
        toolbar.Controls.Add(_reportType);
        toolbar.Controls.Add(_search);

        ModernButton searchButton = new() { Text = "Search", Location = new Point(598, 16), Size = new Size(100, 38), BaseColor = AppTheme.LightBlue, HoverColor = Color.FromArgb(37, 99, 235) };
        searchButton.Click += (_, _) => LoadReport();
        toolbar.Controls.Add(searchButton);

        ModernButton clearButton = new() { Text = "Clear", Location = new Point(714, 16), Size = new Size(100, 38), BaseColor = AppTheme.TextMuted, HoverColor = ControlPaint.Dark(AppTheme.TextMuted) };
        clearButton.Click += (_, _) => { _search.Clear(); LoadReport(); };
        toolbar.Controls.Add(clearButton);

        ModernPanel list = new() { Dock = DockStyle.Fill };
        Controls.Add(list);
        toolbar.BringToFront();
        list.Controls.Add(_grid);
        _grid.Dock = DockStyle.Fill;
    }

    private void LoadReport()
    {
        try
        {
            string search = "%" + _search.Text.Trim() + "%";
            switch (_reportType.Text)
            {
                case "Late Returns":
                    UiFactory.BindGrid(_grid, DbConnection.GetDataTable("""
                        SELECT l.LoanID, b.Title, m.FirstName + ' ' + m.LastName AS Member,
                               l.ExpectedReturnDate, l.ActualReturnDate,
                               CASE WHEN l.LoanStatus='Borrowed' THEN DATEDIFF(DAY, l.ExpectedReturnDate, GETDATE())
                                    ELSE DATEDIFF(DAY, l.ExpectedReturnDate, l.ActualReturnDate) END AS DaysLate,
                               l.LoanStatus
                        FROM Loans l
                        INNER JOIN Books b ON b.BookID = l.BookID
                        INNER JOIN Members m ON m.MemberID = l.MemberID
                        WHERE (l.ExpectedReturnDate < CAST(GETDATE() AS DATE) AND l.LoanStatus='Borrowed'
                               OR l.LoanStatus='Returned Late')
                          AND (b.Title LIKE @Search OR m.FirstName LIKE @Search OR m.LastName LIKE @Search)
                        ORDER BY l.ExpectedReturnDate
                        """, new SqlParameter("@Search", search)));
                    break;
                case "Available Books":
                    UiFactory.BindGrid(_grid, DbConnection.GetDataTable("""
                        SELECT BookID, Title, Author, ISBN, Category, Quantity, AvailableQty
                        FROM Books
                        WHERE AvailableQty > 0 AND (Title LIKE @Search OR Author LIKE @Search OR Category LIKE @Search)
                        ORDER BY Title
                        """, new SqlParameter("@Search", search)));
                    break;
                case "Members with Loans":
                    UiFactory.BindGrid(_grid, DbConnection.GetDataTable("""
                        SELECT m.MemberID, m.FirstName, m.LastName, m.MemberType, COUNT(l.LoanID) AS TotalLoans,
                               SUM(CASE WHEN l.LoanStatus='Borrowed' THEN 1 ELSE 0 END) AS ActiveLoans
                        FROM Members m
                        LEFT JOIN Loans l ON l.MemberID = m.MemberID
                        WHERE m.FirstName LIKE @Search OR m.LastName LIKE @Search OR m.Email LIKE @Search
                        GROUP BY m.MemberID, m.FirstName, m.LastName, m.MemberType
                        ORDER BY TotalLoans DESC
                        """, new SqlParameter("@Search", search)));
                    break;
                default:
                    UiFactory.BindGrid(_grid, DbConnection.GetDataTable("""
                        SELECT l.LoanID, b.Title, m.FirstName + ' ' + m.LastName AS Member,
                               l.LoanDate, l.ExpectedReturnDate, l.ActualReturnDate, l.LoanStatus
                        FROM Loans l
                        INNER JOIN Books b ON b.BookID = l.BookID
                        INNER JOIN Members m ON m.MemberID = l.MemberID
                        WHERE b.Title LIKE @Search OR m.FirstName LIKE @Search OR m.LastName LIKE @Search OR l.LoanStatus LIKE @Search
                        ORDER BY l.LoanID DESC
                        """, new SqlParameter("@Search", search)));
                    break;
            }
        }
        catch (Exception ex)
        {
            MessageBox.Show("Report error: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}
