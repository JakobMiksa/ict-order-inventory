using ICT.Desktop.ServiceAccess;
using ICT.Model;

namespace ICT.Desktop;

public partial class LoginForm : Form
{
    private readonly MemberService _memberService = new MemberService();

    public LoginForm()
    {
        InitializeComponent();
    }

    private async void loginButton_Click(object sender, EventArgs e)
    {
        Login login = new Login();
        login.Email = emailTextBox.Text;
        login.Password = passwordTextBox.Text;

        try
        {
            Member? member = await _memberService.Login(login);
            if (member == null)
            {
                messageLabel.Text = "Forkert e-mail eller adgangskode.";
                return;
            }

            if (!member.IsAdmin)
            {
                messageLabel.Text = "Kun administratoren kan bruge PC-programmet.";
                return;
            }

            DialogResult = DialogResult.OK;
            Close();
        }
        catch (InvalidOperationException ex)
        {
            messageLabel.Text = ex.Message;
        }
    }
}
