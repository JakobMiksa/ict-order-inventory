using System.Net.Http.Json;
using ICT.Model;

namespace ICT.Desktop;

public partial class RoundForm : Form
{
    private readonly HttpClient _client = new HttpClient { BaseAddress = new Uri("http://localhost:5003/") };

    public RoundForm()
    {
        InitializeComponent();
    }

    private async void RoundForm_Load(object sender, EventArgs e)
    {
        startPicker.Value = DateTime.Today.AddHours(DateTime.Now.Hour + 1);
        deadlinePicker.Value = startPicker.Value.AddDays(14);
        await LoadRounds();
    }

    private async Task LoadRounds()
    {
        try
        {
            List<OrderRound> rounds = (await _client.GetFromJsonAsync<List<OrderRound>>("api/rounds"))!;
            roundsGrid.DataSource = rounds;
            roundsGrid.Columns["Id"]!.HeaderText = "Runde";
            roundsGrid.Columns["Start"]!.DefaultCellStyle.Format = "dd-MM-yyyy HH:mm";
            roundsGrid.Columns["Deadline"]!.HeaderText = "Frist";
            roundsGrid.Columns["Deadline"]!.DefaultCellStyle.Format = "dd-MM-yyyy HH:mm";
        }
        catch (HttpRequestException)
        {
            messageLabel.Text = "Kan ikke få forbindelse til serveren.";
        }
    }

    private async void createButton_Click(object sender, EventArgs e)
    {
        OrderRound round = new OrderRound();
        round.Start = startPicker.Value;
        round.Deadline = deadlinePicker.Value;

        try
        {
            HttpResponseMessage response = await _client.PostAsJsonAsync("api/rounds", round);
            if (response.IsSuccessStatusCode)
            {
                messageLabel.Text = "Runden er oprettet.";
                await LoadRounds();
            }
            else
            {
                messageLabel.Text = await response.Content.ReadAsStringAsync();
            }
        }
        catch (HttpRequestException)
        {
            messageLabel.Text = "Kan ikke få forbindelse til serveren.";
        }
    }

    private async void closeButton_Click(object sender, EventArgs e)
    {
        OrderRound? round = roundsGrid.CurrentRow?.DataBoundItem as OrderRound;
        if (round == null)
        {
            messageLabel.Text = "Vælg en runde.";
            return;
        }

        try
        {
            HttpResponseMessage response = await _client.PostAsync($"api/rounds/{round.Id}/close", null);
            if (response.IsSuccessStatusCode)
            {
                messageLabel.Text = $"Runde {round.Id} er lukket.";
                await LoadRounds();
            }
            else
            {
                messageLabel.Text = await response.Content.ReadAsStringAsync();
            }
        }
        catch (HttpRequestException)
        {
            messageLabel.Text = "Kan ikke få forbindelse til serveren.";
        }
    }
}
