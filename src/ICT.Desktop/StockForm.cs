using ICT.Desktop.ServiceAccess;
using ICT.Model;

namespace ICT.Desktop;

public partial class StockForm : Form
{
    private readonly ProductService _productService = new ProductService();

    public StockForm()
    {
        InitializeComponent();
    }

    private async void StockForm_Load(object sender, EventArgs e)
    {
        await LoadProducts();
    }

    private async Task LoadProducts()
    {
        try
        {
            List<Product> products = await _productService.GetAll();
            productsGrid.DataSource = products;
            productsGrid.Columns["Name"]!.HeaderText = "Vare";
            productsGrid.Columns["Price"]!.HeaderText = "Pris";
            productsGrid.Columns["StockQuantity"]!.HeaderText = "På lager";
        }
        catch (InvalidOperationException ex)
        {
            messageLabel.Text = ex.Message;
        }
    }

    private async void addStockButton_Click(object sender, EventArgs e)
    {
        Product? product = productsGrid.CurrentRow?.DataBoundItem as Product;
        if (product == null)
        {
            messageLabel.Text = "Vælg en vare.";
            return;
        }

        int amount = (int)amountUpDown.Value;

        try
        {
            await _productService.AddStock(product.Id, amount);
            messageLabel.Text = $"{amount} stk. {product.Name} er lagt på lager.";
            await LoadProducts();
        }
        catch (InvalidOperationException ex)
        {
            messageLabel.Text = ex.Message;
        }
    }

    private void productsGrid_SelectionChanged(object sender, EventArgs e)
    {
        Product? product = productsGrid.CurrentRow?.DataBoundItem as Product;
        if (product != null)
        {
            nameTextBox.Text = product.Name;
            priceUpDown.Value = product.Price;
        }
    }

    private async void createButton_Click(object sender, EventArgs e)
    {
        Product product = new Product();
        product.Name = nameTextBox.Text;
        product.Price = priceUpDown.Value;

        try
        {
            await _productService.Create(product);
            messageLabel.Text = $"{product.Name} er oprettet.";
            await LoadProducts();
        }
        catch (InvalidOperationException ex)
        {
            messageLabel.Text = ex.Message;
        }
    }

    private async void saveButton_Click(object sender, EventArgs e)
    {
        Product? selected = productsGrid.CurrentRow?.DataBoundItem as Product;
        if (selected == null)
        {
            messageLabel.Text = "Vælg en vare.";
            return;
        }

        Product product = new Product();
        product.Id = selected.Id;
        product.Name = nameTextBox.Text;
        product.Price = priceUpDown.Value;

        try
        {
            await _productService.Update(product);
            messageLabel.Text = $"{product.Name} er gemt.";
            await LoadProducts();
        }
        catch (InvalidOperationException ex)
        {
            messageLabel.Text = ex.Message;
        }
    }

    private void roundsButton_Click(object sender, EventArgs e)
    {
        RoundForm roundForm = new RoundForm();
        roundForm.ShowDialog();
    }
}
