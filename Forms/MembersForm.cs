using System.Data.SqlClient;
using SchoolLibraryManager.Classes;
using SchoolLibraryManager.Database;

namespace SchoolLibraryManager.Forms;

public class MembersForm : Form
{
    private readonly DataGridView _grid = UiFactory.Grid();
    private readonly TextBox _firstName = UiFactory.TextBox(140, 44);
    private readonly TextBox _lastName = UiFactory.TextBox(140, 89);
    private readonly ComboBox _memberType = UiFactory.ComboBox(140, 134);
    private readonly TextBox _email = UiFactory.TextBox(140, 179);
    private readonly TextBox _phone = UiFactory.TextBox(140, 224);
    private readonly TextBox _search = UiFactory.TextBox(0, 0, 300);
    private int _selectedMemberId;

    public MembersForm()
    {
        BackColor = AppTheme.LightGray;
        BuildLayout();
        LoadMembers();
    }

    private void BuildLayout()
    {
        _memberType.Items.AddRange(["Student", "Teacher", "Staff", "Guest"]);
        _memberType.SelectedIndex = 0;

        TableLayoutPanel root = new() { Dock = DockStyle.Fill, ColumnCount = 2, BackColor = AppTheme.LightGray };
        root.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 440));
        root.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        Controls.Add(root);

        ModernPanel form = new() { Dock = DockStyle.Fill, Margin = new Padding(0, 0, 18, 0) };
        root.Controls.Add(form, 0, 0);
        form.Controls.Add(new Label { Text = "Member Details", Font = AppTheme.TitleFont(15f), ForeColor = AppTheme.DarkBlue, Location = new Point(24, 8), Size = new Size(300, 32) });
        form.Controls.Add(UiFactory.Label("First Name", 28, 48)); form.Controls.Add(_firstName);
        form.Controls.Add(UiFactory.Label("Last Name", 28, 93)); form.Controls.Add(_lastName);
        form.Controls.Add(UiFactory.Label("Member Type", 28, 138)); form.Controls.Add(_memberType);
        form.Controls.Add(UiFactory.Label("Email", 28, 183)); form.Controls.Add(_email);
        form.Controls.Add(UiFactory.Label("Phone", 28, 228)); form.Controls.Add(_phone);
        AddButton(form, "Add", 28, 300, AppTheme.Success, (_, _) => AddMember());
        AddButton(form, "Update", 134, 300, AppTheme.LightBlue, (_, _) => UpdateMember());
        AddButton(form, "Delete", 240, 300, AppTheme.Danger, (_, _) => DeleteMember());
        AddButton(form, "Clear", 28, 354, AppTheme.TextMuted, (_, _) => ClearForm());

        ModernPanel list = new() { Dock = DockStyle.Fill };
        root.Controls.Add(list, 1, 0);
        Panel searchBar = new() { Dock = DockStyle.Top, Height = 56, BackColor = Color.White };
        _search.Location = new Point(0, 12);
        searchBar.Controls.Add(_search);
        AddButton(searchBar, "Search", 318, 10, AppTheme.LightBlue, (_, _) => LoadMembers(_search.Text.Trim()));
        AddButton(searchBar, "All", 424, 10, AppTheme.TextMuted, (_, _) => { _search.Clear(); LoadMembers(); });
        list.Controls.Add(_grid);
        list.Controls.Add(searchBar);
        _grid.Dock = DockStyle.Fill;
        _grid.CellClick += (_, e) => SelectRow(e.RowIndex);
    }

    private static void AddButton(Control parent, string text, int x, int y, Color color, EventHandler click)
    {
        ModernButton button = new() { Text = text, Location = new Point(x, y), Size = new Size(92, 38), BaseColor = color, HoverColor = ControlPaint.Dark(color) };
        button.Click += click;
        parent.Controls.Add(button);
    }

    private void LoadMembers(string search = "")
    {
        string sql = "SELECT MemberID, FirstName, LastName, MemberType, Email, Phone FROM Members";
        if (!string.IsNullOrWhiteSpace(search))
        {
            sql += " WHERE FirstName LIKE @Search OR LastName LIKE @Search OR Email LIKE @Search OR Phone LIKE @Search";
            UiFactory.BindGrid(_grid, DbConnection.GetDataTable(sql, new SqlParameter("@Search", "%" + search + "%")));
            return;
        }
        UiFactory.BindGrid(_grid, DbConnection.GetDataTable(sql + " ORDER BY LastName, FirstName"));
    }

    private bool ValidateForm()
    {
        if (string.IsNullOrWhiteSpace(_firstName.Text) || string.IsNullOrWhiteSpace(_lastName.Text) || string.IsNullOrWhiteSpace(_memberType.Text))
        {
            MessageBox.Show("First name, last name, and member type are required.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return false;
        }
        return true;
    }

    private void AddMember()
    {
        if (!ValidateForm()) return;
        int result = DbConnection.Execute("""
            INSERT INTO Members (FirstName, LastName, MemberType, Email, Phone)
            VALUES (@FirstName, @LastName, @MemberType, @Email, @Phone)
            """, Params());
        if (result > 0) { MessageBox.Show("Member added successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information); ClearForm(); LoadMembers(); }
    }

    private void UpdateMember()
    {
        if (_selectedMemberId == 0 || !ValidateForm()) return;
        int result = DbConnection.Execute("""
            UPDATE Members SET FirstName=@FirstName, LastName=@LastName, MemberType=@MemberType, Email=@Email, Phone=@Phone
            WHERE MemberID=@MemberID
            """, Params(new SqlParameter("@MemberID", _selectedMemberId)));
        if (result > 0) { MessageBox.Show("Member updated successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information); ClearForm(); LoadMembers(); }
    }

    private void DeleteMember()
    {
        if (_selectedMemberId == 0) return;
        object? active = DbConnection.Scalar("SELECT COUNT(*) FROM Loans WHERE MemberID=@MemberID AND LoanStatus='Borrowed'", new SqlParameter("@MemberID", _selectedMemberId));
        if (Convert.ToInt32(active ?? 0) > 0)
        {
            MessageBox.Show("Cannot delete a member with active loans.", "Delete Blocked", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }
        if (MessageBox.Show("Delete selected member?", "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
        int result = DbConnection.Execute("DELETE FROM Members WHERE MemberID=@MemberID", new SqlParameter("@MemberID", _selectedMemberId));
        if (result > 0) { MessageBox.Show("Member deleted successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information); ClearForm(); LoadMembers(); }
    }

    private SqlParameter[] Params(params SqlParameter[] extra)
    {
        List<SqlParameter> values =
        [
            new("@FirstName", _firstName.Text.Trim()),
            new("@LastName", _lastName.Text.Trim()),
            new("@MemberType", _memberType.Text.Trim()),
            new("@Email", _email.Text.Trim()),
            new("@Phone", _phone.Text.Trim())
        ];
        values.AddRange(extra);
        return values.ToArray();
    }

    private void SelectRow(int rowIndex)
    {
        if (rowIndex < 0) return;
        DataGridViewRow row = _grid.Rows[rowIndex];
        _selectedMemberId = Convert.ToInt32(row.Cells["MemberID"].Value);
        _firstName.Text = Convert.ToString(row.Cells["FirstName"].Value) ?? "";
        _lastName.Text = Convert.ToString(row.Cells["LastName"].Value) ?? "";
        _memberType.Text = Convert.ToString(row.Cells["MemberType"].Value) ?? "";
        _email.Text = Convert.ToString(row.Cells["Email"].Value) ?? "";
        _phone.Text = Convert.ToString(row.Cells["Phone"].Value) ?? "";
    }

    private void ClearForm()
    {
        _selectedMemberId = 0;
        _firstName.Clear();
        _lastName.Clear();
        _memberType.SelectedIndex = 0;
        _email.Clear();
        _phone.Clear();
    }
}
