using ICT.Desktop.ServiceAccess;
using ICT.Model;

namespace ICT.Desktop;

public partial class RoundForm : Form
{
    private readonly RoundService _roundService = new RoundService();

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
            List<OrderRound> rounds = await _roundService.GetAll();
            roundsGrid.DataSource = rounds;
            roundsGrid.Columns["Id"]!.HeaderText = "Runde";
            roundsGrid.Columns["Start"]!.DefaultCellStyle.Format = "dd-MM-yyyy HH:mm";
            roundsGrid.Columns["Deadline"]!.HeaderText = "Frist";
            roundsGrid.Columns["Deadline"]!.DefaultCellStyle.Format = "dd-MM-yyyy HH:mm";
        }
        catch (InvalidOperationException ex)
        {
            messageLabel.Text = ex.Message;
        }
    }

    private async void createButton_Click(object sender, EventArgs e)
    {
        OrderRound round = new OrderRound();
        round.Start = startPicker.Value;
        round.Deadline = deadlinePicker.Value;

        try
        {
            await _roundService.Create(round);
            messageLabel.Text = "Runden er oprettet.";
            await LoadRounds();
        }
        catch (InvalidOperationException ex)
        {
            messageLabel.Text = ex.Message;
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
            await _roundService.Close(round.Id);
            messageLabel.Text = $"Runde {round.Id} er lukket.";
            await LoadRounds();
        }
        catch (InvalidOperationException ex)
        {
            messageLabel.Text = ex.Message;
        }
    }
}
