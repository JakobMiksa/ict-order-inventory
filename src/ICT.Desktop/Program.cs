namespace ICT.Desktop;

static class Program
{
    public const string ApiUrl = "http://localhost:5003/";

    [STAThread]
    static void Main()
    {
        ApplicationConfiguration.Initialize();

        LoginForm loginForm = new LoginForm();
        if (loginForm.ShowDialog() == DialogResult.OK)
        {
            Application.Run(new StockForm());
        }
    }    
}