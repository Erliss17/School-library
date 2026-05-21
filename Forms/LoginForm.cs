using System.Data;
using System.Data.SqlClient;
using SchoolLibraryManager.Classes;
using SchoolLibraryManager.Database;
using SchoolLibraryManager.Models;

namespace SchoolLibraryManager.Forms;

public class LoginForm : Form
{
    private readonly TextBox _username = UiFactory.TextBox(0, 0, 310);
    private readonly TextBox _password = UiFactory.TextBox(0, 0, 310);

    public LoginForm()
    {
        Text = "Login - School Library Manager";
        StartPosition = FormStartPosition.CenterScreen;
        Size = new Size(980, 640);
        MinimumSize = new Size(900, 580);
        BackColor = AppTheme.LightGray;
        Font = AppTheme.BodyFont();
        BuildLayout();
    }

    private void BuildLayout()
    {
        ModernPanel card = new()
        {
            Size = new Size(430, 470),
            Location = new Point((ClientSize.Width - 430) / 2, (ClientSize.Height - 470) / 2),
            Anchor = AnchorStyles.None
        };
        Controls.Add(card);

        Label badge = new()
        {
            Text = "SLM",
            Font = AppTheme.TitleFont(20f),
            ForeColor = Color.White,
            BackColor = AppTheme.LightBlue,
            TextAlign = ContentAlignment.MiddleCenter,
            Location = new Point(170, 28),
            Size = new Size(86, 60)
        };
        card.Controls.Add(badge);

        Label title = new()
        {
            Text = "School Library Manager",
            Font = AppTheme.TitleFont(20f),
            ForeColor = AppTheme.DarkBlue,
            TextAlign = ContentAlignment.MiddleCenter,
            Location = new Point(24, 110),
            Size = new Size(382, 36)
        };
        card.Controls.Add(title);

        Label subtitle = new()
        {
            Text = "Sign in to continue",
            Font = AppTheme.BodyFont(10f),
            ForeColor = AppTheme.TextMuted,
            TextAlign = ContentAlignment.MiddleCenter,
            Location = new Point(24, 148),
            Size = new Size(382, 26)
        };
        card.Controls.Add(subtitle);

        card.Controls.Add(UiFactory.Label("Username", 60, 204, 310));
        _username.Location = new Point(60, 232);
        card.Controls.Add(_username);

        card.Controls.Add(UiFactory.Label("Password", 60, 278, 310));
        _password.Location = new Point(60, 306);
        _password.UseSystemPasswordChar = true;
        card.Controls.Add(_password);

        ModernButton login = new()
        {
            Text = "Login",
            Location = new Point(60, 368),
            Size = new Size(310, 44)
        };
        login.Click += (_, _) => TryLogin();
        card.Controls.Add(login);

        AcceptButton = login;
    }

    private void TryLogin()
    {
        if (string.IsNullOrWhiteSpace(_username.Text) || string.IsNullOrWhiteSpace(_password.Text))
        {
            MessageBox.Show("Please enter username and password.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        try
        {
            DataTable table = DbConnection.GetDataTable(
                "SELECT TOP 1 * FROM Users WHERE Username=@Username AND Password=@Password",
                new SqlParameter("@Username", _username.Text.Trim()),
                new SqlParameter("@Password", _password.Text.Trim()));

            if (table.Rows.Count == 0)
            {
                MessageBox.Show("Incorrect username or password.", "Login Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            DataRow row = table.Rows[0];
            UserSession.UserId = Convert.ToInt32(row["UserID"]);
            UserSession.FullName = row["FullName"].ToString() ?? "";
            UserSession.Username = row["Username"].ToString() ?? "";
            UserSession.Role = row["Role"].ToString() ?? "";
            Hide();
            new MainForm().Show();
        }
        catch (Exception ex)
        {
            MessageBox.Show("Login error: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}
