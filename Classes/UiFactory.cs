using System.Data;

namespace SchoolLibraryManager.Classes;

public static class UiFactory
{
    public static Label Label(string text, int x, int y, int width = 120)
    {
        return new Label
        {
            Text = text,
            Location = new Point(x, y),
            Size = new Size(width, 24),
            Font = AppTheme.BodyBold(),
            ForeColor = AppTheme.TextDark
        };
    }

    public static TextBox TextBox(int x, int y, int width = 240)
    {
        return new TextBox
        {
            Location = new Point(x, y),
            Size = new Size(width, 28),
            Font = AppTheme.BodyFont(),
            BorderStyle = BorderStyle.FixedSingle
        };
    }

    public static ComboBox ComboBox(int x, int y, int width = 240)
    {
        return new ComboBox
        {
            Location = new Point(x, y),
            Size = new Size(width, 30),
            Font = AppTheme.BodyFont(),
            DropDownStyle = ComboBoxStyle.DropDownList
        };
    }

    public static DataGridView Grid()
    {
        DataGridView grid = new()
        {
            BackgroundColor = Color.White,
            BorderStyle = BorderStyle.None,
            AllowUserToAddRows = false,
            AllowUserToDeleteRows = false,
            ReadOnly = true,
            AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
            SelectionMode = DataGridViewSelectionMode.FullRowSelect,
            MultiSelect = false,
            RowHeadersVisible = false,
            Font = AppTheme.BodyFont(9.5f),
            EnableHeadersVisualStyles = false
        };
        grid.ColumnHeadersDefaultCellStyle.BackColor = AppTheme.DarkBlue;
        grid.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
        grid.ColumnHeadersDefaultCellStyle.Font = AppTheme.BodyBold(9.5f);
        grid.ColumnHeadersHeight = 38;
        grid.DefaultCellStyle.SelectionBackColor = Color.FromArgb(219, 234, 254);
        grid.DefaultCellStyle.SelectionForeColor = AppTheme.TextDark;
        grid.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(248, 250, 252);
        grid.RowTemplate.Height = 34;
        return grid;
    }

    public static void BindGrid(DataGridView grid, DataTable table)
    {
        grid.DataSource = table;
        foreach (DataGridViewColumn column in grid.Columns)
        {
            column.SortMode = DataGridViewColumnSortMode.Automatic;
        }
    }
}
