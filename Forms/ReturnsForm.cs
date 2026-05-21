using System.Data.SqlClient;
using SchoolLibraryManager.Classes;
using SchoolLibraryManager.Database;

namespace SchoolLibraryManager.Forms;

public class ReturnsForm : Form
{
    private readonly DataGridView _grid = UiFactory.Grid();
    private readonly DateTimePicker _returnDate = new() { Location = new Point(150, 28), Size = new Size(220, 30), Format = DateTimePickerFormat.Short, Font = AppTheme.BodyFont() };
    private int _selectedLoanId;
    private int _selectedBookId;
    private DateTime _expectedReturnDate;

    public ReturnsForm()
    {
        BackColor = AppTheme.LightGray;
        BuildLayout();
        LoadActiveLoans();
    }

    private void BuildLayout()
    {
        ModernPanel panel = new() { Dock = DockStyle.Top, Height = 94, Margin = new Padding(0, 0, 0, 18) };
        Controls.Add(panel);
        panel.Controls.Add(UiFactory.Label("Return Date", 28, 32));
        _returnDate.Value = DateTime.Today;
        panel.Controls.Add(_returnDate);
        ModernButton button = new() { Text = "Return Book", Location = new Point(392, 24), Size = new Size(140, 40), BaseColor = AppTheme.Success, HoverColor = ControlPaint.Dark(AppTheme.Success) };
        button.Click += (_, _) => ReturnBook();
        panel.Controls.Add(button);

        ModernPanel list = new() { Dock = DockStyle.Fill };
        Controls.Add(list);
        panel.BringToFront();
        list.Controls.Add(_grid);
        _grid.Dock = DockStyle.Fill;
        _grid.CellClick += (_, e) => SelectLoan(e.RowIndex);
    }

    private void LoadActiveLoans()
    {
        UiFactory.BindGrid(_grid, DbConnection.GetDataTable("""
            SELECT l.LoanID, l.BookID, b.Title, m.FirstName + ' ' + m.LastName AS Member,
                   l.LoanDate, l.ExpectedReturnDate,
                   CASE WHEN l.ExpectedReturnDate < CAST(GETDATE() AS DATE) THEN 'Late' ELSE 'Borrowed' END AS CurrentStatus
            FROM Loans l
            INNER JOIN Books b ON b.BookID = l.BookID
            INNER JOIN Members m ON m.MemberID = l.MemberID
            WHERE l.LoanStatus='Borrowed'
            ORDER BY l.ExpectedReturnDate
            """));
    }

    private void SelectLoan(int rowIndex)
    {
        if (rowIndex < 0) return;
        DataGridViewRow row = _grid.Rows[rowIndex];
        _selectedLoanId = Convert.ToInt32(row.Cells["LoanID"].Value);
        _selectedBookId = Convert.ToInt32(row.Cells["BookID"].Value);
        _expectedReturnDate = Convert.ToDateTime(row.Cells["ExpectedReturnDate"].Value);
    }

    private void ReturnBook()
    {
        if (_selectedLoanId == 0)
        {
            MessageBox.Show("Select an active loan first.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        object? status = DbConnection.Scalar("SELECT LoanStatus FROM Loans WHERE LoanID=@LoanID", new SqlParameter("@LoanID", _selectedLoanId));
        if (!string.Equals(status?.ToString(), "Borrowed", StringComparison.OrdinalIgnoreCase))
        {
            MessageBox.Show("This loan has already been returned.", "Return Blocked", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        string newStatus = _returnDate.Value.Date > _expectedReturnDate.Date ? "Returned Late" : "Returned";
        int result = DbConnection.Execute("""
            BEGIN TRANSACTION;
            UPDATE Loans SET ActualReturnDate=@ActualReturnDate, LoanStatus=@LoanStatus WHERE LoanID=@LoanID AND LoanStatus='Borrowed';
            UPDATE Books SET AvailableQty = AvailableQty + 1 WHERE BookID=@BookID;
            COMMIT TRANSACTION;
            """,
            new SqlParameter("@ActualReturnDate", _returnDate.Value.Date),
            new SqlParameter("@LoanStatus", newStatus),
            new SqlParameter("@LoanID", _selectedLoanId),
            new SqlParameter("@BookID", _selectedBookId));

        if (result >= 0)
        {
            MessageBox.Show("Book returned successfully. Status: " + newStatus, "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            _selectedLoanId = 0;
            _selectedBookId = 0;
            LoadActiveLoans();
        }
    }
}
