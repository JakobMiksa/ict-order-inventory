using System.Net.Http.Json;
using ICT.Model;

namespace ICT.Desktop;

public partial class LoginForm : Form
{
    private readonly HttpClient _client = new HttpClient { BaseAddress = new Uri("http://localhost:5003/") };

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
            HttpResponseMessage response = await _client.PostAsJsonAsync("api/members/login", login);
            if (!response.IsSuccessStatusCode)
            {
                messageLabel.Text = await response.Content.ReadAsStringAsync();
                return;
            }

            Member member = (await response.Content.ReadFromJsonAsync<Member>())!;
            if (!member.IsAdmin)
            {
                messageLabel.Text = "Kun administratoren kan bruge PC-programmet.";
                return;
            }

            DialogResult = DialogResult.OK;
            Close();
        }
        catch (HttpRequestException)
        {
            messageLabel.Text = "Kan ikke få forbindelse til serveren.";
        }
    }
}
