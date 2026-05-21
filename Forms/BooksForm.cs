using System.Data.SqlClient;
using SchoolLibraryManager.Classes;
using SchoolLibraryManager.Database;

namespace SchoolLibraryManager.Forms;

public class BooksForm : Form
{
    private readonly DataGridView _grid = UiFactory.Grid();
    private readonly TextBox _title = UiFactory.TextBox(130, 30);
    private readonly TextBox _author = UiFactory.TextBox(130, 75);
    private readonly TextBox _isbn = UiFactory.TextBox(130, 120);
    private readonly TextBox _category = UiFactory.TextBox(130, 165);
    private readonly NumericUpDown _quantity = new() { Location = new Point(130, 210), Size = new Size(240, 28), Minimum = 0, Maximum = 100000, Font = AppTheme.BodyFont() };
    private readonly NumericUpDown _available = new() { Location = new Point(130, 255), Size = new Size(240, 28), Minimum = 0, Maximum = 100000, Font = AppTheme.BodyFont() };
    private readonly TextBox _search = UiFactory.TextBox(0, 0, 300);
    private int _selectedBookId;

    public BooksForm()
    {
        BackColor = AppTheme.LightGray;
        BuildLayout();
        LoadBooks();
    }

    private void BuildLayout()
    {
        TableLayoutPanel root = new() { Dock = DockStyle.Fill, ColumnCount = 2, BackColor = AppTheme.LightGray };
        root.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 430));
        root.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        Controls.Add(root);

        ModernPanel form = new() { Dock = DockStyle.Fill, Margin = new Padding(0, 0, 18, 0) };
        root.Controls.Add(form, 0, 0);

        form.Controls.Add(Header("Book Details"));
        form.Controls.Add(UiFactory.Label("Title", 28, 34)); form.Controls.Add(_title);
        form.Controls.Add(UiFactory.Label("Author", 28, 79)); form.Controls.Add(_author);
        form.Controls.Add(UiFactory.Label("ISBN", 28, 124)); form.Controls.Add(_isbn);
        form.Controls.Add(UiFactory.Label("Category", 28, 169)); form.Controls.Add(_category);
        form.Controls.Add(UiFactory.Label("Quantity", 28, 214)); form.Controls.Add(_quantity);
        form.Controls.Add(UiFactory.Label("Available", 28, 259)); form.Controls.Add(_available);

        AddButton(form, "Add", 28, 320, AppTheme.Success, (_, _) => AddBook());
        AddButton(form, "Update", 134, 320, AppTheme.LightBlue, (_, _) => UpdateBook());
        AddButton(form, "Delete", 240, 320, AppTheme.Danger, (_, _) => DeleteBook());
        AddButton(form, "Clear", 28, 374, AppTheme.TextMuted, (_, _) => ClearForm());

        ModernPanel list = new() { Dock = DockStyle.Fill };
        root.Controls.Add(list, 1, 0);
        Panel searchBar = new() { Dock = DockStyle.Top, Height = 56, BackColor = Color.White };
        _search.Location = new Point(0, 12);
        searchBar.Controls.Add(_search);
        AddButton(searchBar, "Search", 318, 10, AppTheme.LightBlue, (_, _) => LoadBooks(_search.Text.Trim()));
        AddButton(searchBar, "All", 424, 10, AppTheme.TextMuted, (_, _) => { _search.Clear(); LoadBooks(); });
        list.Controls.Add(_grid);
        list.Controls.Add(searchBar);
        _grid.Dock = DockStyle.Fill;
        _grid.CellClick += (_, e) => SelectRow(e.RowIndex);
    }

    private static Label Header(string text) => new() { Text = text, Font = AppTheme.TitleFont(15f), ForeColor = AppTheme.DarkBlue, Location = new Point(24, 0), Size = new Size(300, 32) };

    private static void AddButton(Control parent, string text, int x, int y, Color color, EventHandler click)
    {
        ModernButton button = new() { Text = text, Location = new Point(x, y), Size = new Size(92, 38), BaseColor = color, HoverColor = ControlPaint.Dark(color) };
        button.Click += click;
        parent.Controls.Add(button);
    }

    private void LoadBooks(string search = "")
    {
        string sql = "SELECT BookID, Title, Author, ISBN, Category, Quantity, AvailableQty FROM Books";
        if (!string.IsNullOrWhiteSpace(search))
        {
            sql += " WHERE Title LIKE @Search OR Author LIKE @Search OR Category LIKE @Search";
            UiFactory.BindGrid(_grid, DbConnection.GetDataTable(sql, new SqlParameter("@Search", "%" + search + "%")));
            return;
        }
        UiFactory.BindGrid(_grid, DbConnection.GetDataTable(sql + " ORDER BY Title"));
    }

    private bool ValidateForm()
    {
        if (string.IsNullOrWhiteSpace(_title.Text) || string.IsNullOrWhiteSpace(_author.Text) || string.IsNullOrWhiteSpace(_isbn.Text) || string.IsNullOrWhiteSpace(_category.Text))
        {
            MessageBox.Show("All book fields are required.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return false;
        }
        if (_quantity.Value <= 0)
        {
            MessageBox.Show("Quantity must be positive.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return false;
        }
        if (_available.Value > _quantity.Value)
        {
            MessageBox.Show("Available quantity cannot exceed total quantity.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return false;
        }
        return true;
    }

    private void AddBook()
    {
        if (!ValidateForm()) return;
        int result = DbConnection.Execute("""
            INSERT INTO Books (Title, Author, ISBN, Category, Quantity, AvailableQty)
            VALUES (@Title, @Author, @ISBN, @Category, @Quantity, @AvailableQty)
            """, Params());
        if (result > 0) { MessageBox.Show("Book added successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information); ClearForm(); LoadBooks(); }
    }

    private void UpdateBook()
    {
        if (_selectedBookId == 0 || !ValidateForm()) return;
        int result = DbConnection.Execute("""
            UPDATE Books SET Title=@Title, Author=@Author, ISBN=@ISBN, Category=@Category, Quantity=@Quantity, AvailableQty=@AvailableQty
            WHERE BookID=@BookID
            """, Params(new SqlParameter("@BookID", _selectedBookId)));
        if (result > 0) { MessageBox.Show("Book updated successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information); ClearForm(); LoadBooks(); }
    }

    private void DeleteBook()
    {
        if (_selectedBookId == 0) return;
        object? active = DbConnection.Scalar("SELECT COUNT(*) FROM Loans WHERE BookID=@BookID AND LoanStatus='Borrowed'", new SqlParameter("@BookID", _selectedBookId));
        if (Convert.ToInt32(active ?? 0) > 0)
        {
            MessageBox.Show("Cannot delete a book with active loans.", "Delete Blocked", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }
        if (MessageBox.Show("Delete selected book?", "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
        int result = DbConnection.Execute("DELETE FROM Books WHERE BookID=@BookID", new SqlParameter("@BookID", _selectedBookId));
        if (result > 0) { MessageBox.Show("Book deleted successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information); ClearForm(); LoadBooks(); }
    }

    private SqlParameter[] Params(params SqlParameter[] extra)
    {
        List<SqlParameter> values =
        [
            new("@Title", _title.Text.Trim()),
            new("@Author", _author.Text.Trim()),
            new("@ISBN", _isbn.Text.Trim()),
            new("@Category", _category.Text.Trim()),
            new("@Quantity", (int)_quantity.Value),
            new("@AvailableQty", (int)_available.Value)
        ];
        values.AddRange(extra);
        return values.ToArray();
    }

    private void SelectRow(int rowIndex)
    {
        if (rowIndex < 0) return;
        DataGridViewRow row = _grid.Rows[rowIndex];
        _selectedBookId = Convert.ToInt32(row.Cells["BookID"].Value);
        _title.Text = Convert.ToString(row.Cells["Title"].Value) ?? "";
        _author.Text = Convert.ToString(row.Cells["Author"].Value) ?? "";
        _isbn.Text = Convert.ToString(row.Cells["ISBN"].Value) ?? "";
        _category.Text = Convert.ToString(row.Cells["Category"].Value) ?? "";
        _quantity.Value = Convert.ToDecimal(row.Cells["Quantity"].Value);
        _available.Value = Convert.ToDecimal(row.Cells["AvailableQty"].Value);
    }

    private void ClearForm()
    {
        _selectedBookId = 0;
        foreach (TextBox box in new[] { _title, _author, _isbn, _category }) box.Clear();
        _quantity.Value = 0;
        _available.Value = 0;
    }
}
