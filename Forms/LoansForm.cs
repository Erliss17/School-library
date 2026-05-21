using System.Data;
using System.Data.SqlClient;
using SchoolLibraryManager.Classes;
using SchoolLibraryManager.Database;

namespace SchoolLibraryManager.Forms;

public class LoansForm : Form
{
    private readonly ComboBox _books = UiFactory.ComboBox(170, 68, 330);
    private readonly ComboBox _members = UiFactory.ComboBox(170, 118, 330);
    private readonly DateTimePicker _loanDate = new() { Location = new Point(170, 168), Size = new Size(330, 30), Format = DateTimePickerFormat.Short, Font = AppTheme.BodyFont() };
    private readonly DateTimePicker _expectedDate = new() { Location = new Point(170, 218), Size = new Size(330, 30), Format = DateTimePickerFormat.Short, Font = AppTheme.BodyFont() };
    private readonly DataGridView _grid = UiFactory.Grid();

    public LoansForm()
    {
        BackColor = AppTheme.LightGray;
        BuildLayout();
        LoadLookups();
        LoadLoans();
    }

    private void BuildLayout()
    {
        TableLayoutPanel root = new() { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 2, BackColor = AppTheme.LightGray };
        root.RowStyles.Add(new RowStyle(SizeType.Absolute, 330));
        root.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        Controls.Add(root);

        ModernPanel form = new() { Dock = DockStyle.Fill, Margin = new Padding(0, 0, 0, 18) };
        root.Controls.Add(form, 0, 0);
        form.Controls.Add(new Label { Text = "Borrow Book", Font = AppTheme.TitleFont(15f), ForeColor = AppTheme.DarkBlue, Location = new Point(24, 18), Size = new Size(300, 32) });
        form.Controls.Add(UiFactory.Label("Book", 42, 72)); form.Controls.Add(_books);
        form.Controls.Add(UiFactory.Label("Member", 42, 122)); form.Controls.Add(_members);
        form.Controls.Add(UiFactory.Label("Loan Date", 42, 172)); form.Controls.Add(_loanDate);
        form.Controls.Add(UiFactory.Label("Expected Return", 42, 222)); form.Controls.Add(_expectedDate);
        ModernButton save = new() { Text = "Save Loan", Location = new Point(170, 270), Size = new Size(150, 40), BaseColor = AppTheme.LightBlue, HoverColor = Color.FromArgb(37, 99, 235) };
        save.Click += (_, _) => SaveLoan();
        form.Controls.Add(save);

        ModernPanel list = new() { Dock = DockStyle.Fill };
        root.Controls.Add(list, 0, 1);
        list.Controls.Add(_grid);
        _grid.Dock = DockStyle.Fill;

        _loanDate.Value = DateTime.Today;
        _expectedDate.Value = DateTime.Today.AddDays(14);
    }

    private void LoadLookups()
    {
        _books.DataSource = DbConnection.GetDataTable("SELECT BookID, Title + ' - Available: ' + CAST(AvailableQty AS NVARCHAR(10)) AS DisplayText FROM Books ORDER BY Title");
        _books.DisplayMember = "DisplayText";
        _books.ValueMember = "BookID";
        _members.DataSource = DbConnection.GetDataTable("SELECT MemberID, FirstName + ' ' + LastName AS DisplayText FROM Members ORDER BY LastName, FirstName");
        _members.DisplayMember = "DisplayText";
        _members.ValueMember = "MemberID";
    }

    private void LoadLoans()
    {
        UiFactory.BindGrid(_grid, DbConnection.GetDataTable("""
            SELECT l.LoanID, b.Title, m.FirstName + ' ' + m.LastName AS Member,
                   l.LoanDate, l.ExpectedReturnDate, l.ActualReturnDate, l.LoanStatus
            FROM Loans l
            INNER JOIN Books b ON b.BookID = l.BookID
            INNER JOIN Members m ON m.MemberID = l.MemberID
            ORDER BY l.LoanID DESC
            """));
    }

    private void SaveLoan()
    {
        if (_books.SelectedValue == null || _members.SelectedValue == null)
        {
            MessageBox.Show("Select both a book and a member.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }
        if (_expectedDate.Value.Date < _loanDate.Value.Date)
        {
            MessageBox.Show("Expected return date cannot be before loan date.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        int bookId = Convert.ToInt32(_books.SelectedValue);
        int memberId = Convert.ToInt32(_members.SelectedValue);
        object? available = DbConnection.Scalar("SELECT AvailableQty FROM Books WHERE BookID=@BookID", new SqlParameter("@BookID", bookId));
        if (Convert.ToInt32(available ?? 0) <= 0)
        {
            MessageBox.Show("Loan not allowed. This book has no available copies.", "Unavailable", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        int result = DbConnection.Execute("""
            BEGIN TRANSACTION;
            INSERT INTO Loans (BookID, MemberID, LoanDate, ExpectedReturnDate, ActualReturnDate, LoanStatus)
            VALUES (@BookID, @MemberID, @LoanDate, @ExpectedReturnDate, NULL, 'Borrowed');
            UPDATE Books SET AvailableQty = AvailableQty - 1 WHERE BookID=@BookID;
            COMMIT TRANSACTION;
            """,
            new SqlParameter("@BookID", bookId),
            new SqlParameter("@MemberID", memberId),
            new SqlParameter("@LoanDate", _loanDate.Value.Date),
            new SqlParameter("@ExpectedReturnDate", _expectedDate.Value.Date));

        if (result >= 0)
        {
            MessageBox.Show("Loan saved successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            LoadLookups();
            LoadLoans();
        }
    }
}
