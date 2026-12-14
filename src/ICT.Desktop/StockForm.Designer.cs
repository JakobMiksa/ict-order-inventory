namespace ICT.Desktop;

partial class StockForm
{
    private System.ComponentModel.IContainer components = null;

    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null))
        {
            components.Dispose();
        }
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        productsGrid = new DataGridView();
        nameLabel = new Label();
        nameTextBox = new TextBox();
        priceLabel = new Label();
        priceUpDown = new NumericUpDown();
        createButton = new Button();
        saveButton = new Button();
        amountLabel = new Label();
        amountUpDown = new NumericUpDown();
        addStockButton = new Button();
        roundsButton = new Button();
        messageLabel = new Label();
        ((System.ComponentModel.ISupportInitialize)productsGrid).BeginInit();
        ((System.ComponentModel.ISupportInitialize)priceUpDown).BeginInit();
        ((System.ComponentModel.ISupportInitialize)amountUpDown).BeginInit();
        SuspendLayout();
        productsGrid.AllowUserToAddRows = false;
        productsGrid.AllowUserToDeleteRows = false;
        productsGrid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        productsGrid.Location = new Point(12, 12);
        productsGrid.MultiSelect = false;
        productsGrid.Name = "productsGrid";
        productsGrid.ReadOnly = true;
        productsGrid.RowHeadersVisible = false;
        productsGrid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        productsGrid.Size = new Size(460, 250);
        productsGrid.TabIndex = 0;
        productsGrid.SelectionChanged += productsGrid_SelectionChanged;
        nameLabel.AutoSize = true;
        nameLabel.Location = new Point(12, 280);
        nameLabel.Name = "nameLabel";
        nameLabel.Size = new Size(39, 15);
        nameLabel.TabIndex = 1;
        nameLabel.Text = "Navn:";
        nameTextBox.Location = new Point(60, 277);
        nameTextBox.Name = "nameTextBox";
        nameTextBox.Size = new Size(170, 23);
        nameTextBox.TabIndex = 2;
        priceLabel.AutoSize = true;
        priceLabel.Location = new Point(245, 280);
        priceLabel.Name = "priceLabel";
        priceLabel.Size = new Size(30, 15);
        priceLabel.TabIndex = 3;
        priceLabel.Text = "Pris:";
        priceUpDown.DecimalPlaces = 2;
        priceUpDown.Location = new Point(285, 277);
        priceUpDown.Maximum = new decimal(new int[] { 100000, 0, 0, 0 });
        priceUpDown.Name = "priceUpDown";
        priceUpDown.Size = new Size(90, 23);
        priceUpDown.TabIndex = 4;
        createButton.Location = new Point(12, 312);
        createButton.Name = "createButton";
        createButton.Size = new Size(120, 29);
        createButton.TabIndex = 5;
        createButton.Text = "Opret ny vare";
        createButton.UseVisualStyleBackColor = true;
        createButton.Click += createButton_Click;
        saveButton.Location = new Point(140, 312);
        saveButton.Name = "saveButton";
        saveButton.Size = new Size(120, 29);
        saveButton.TabIndex = 6;
        saveButton.Text = "Gem ændringer";
        saveButton.UseVisualStyleBackColor = true;
        saveButton.Click += saveButton_Click;
        amountLabel.AutoSize = true;
        amountLabel.Location = new Point(12, 368);
        amountLabel.Name = "amountLabel";
        amountLabel.Size = new Size(110, 15);
        amountLabel.TabIndex = 7;
        amountLabel.Text = "Antal kommet ind:";
        amountUpDown.Location = new Point(130, 365);
        amountUpDown.Maximum = new decimal(new int[] { 1000, 0, 0, 0 });
        amountUpDown.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
        amountUpDown.Name = "amountUpDown";
        amountUpDown.Size = new Size(80, 23);
        amountUpDown.TabIndex = 8;
        amountUpDown.Value = new decimal(new int[] { 1, 0, 0, 0 });
        addStockButton.Location = new Point(230, 362);
        addStockButton.Name = "addStockButton";
        addStockButton.Size = new Size(120, 29);
        addStockButton.TabIndex = 9;
        addStockButton.Text = "Læg på lager";
        addStockButton.UseVisualStyleBackColor = true;
        addStockButton.Click += addStockButton_Click;
        roundsButton.Location = new Point(352, 312);
        roundsButton.Name = "roundsButton";
        roundsButton.Size = new Size(120, 29);
        roundsButton.TabIndex = 11;
        roundsButton.Text = "Runder";
        roundsButton.UseVisualStyleBackColor = true;
        roundsButton.Click += roundsButton_Click;
        messageLabel.AutoSize = true;
        messageLabel.Location = new Point(12, 404);
        messageLabel.Name = "messageLabel";
        messageLabel.Size = new Size(0, 15);
        messageLabel.TabIndex = 10;
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(484, 433);
        Controls.Add(messageLabel);
        Controls.Add(roundsButton);
        Controls.Add(addStockButton);
        Controls.Add(amountUpDown);
        Controls.Add(amountLabel);
        Controls.Add(saveButton);
        Controls.Add(createButton);
        Controls.Add(priceUpDown);
        Controls.Add(priceLabel);
        Controls.Add(nameTextBox);
        Controls.Add(nameLabel);
        Controls.Add(productsGrid);
        Name = "StockForm";
        Text = "Varer og lager";
        Load += StockForm_Load;
        ((System.ComponentModel.ISupportInitialize)productsGrid).EndInit();
        ((System.ComponentModel.ISupportInitialize)priceUpDown).EndInit();
        ((System.ComponentModel.ISupportInitialize)amountUpDown).EndInit();
        ResumeLayout(false);
        PerformLayout();
    }

    private DataGridView productsGrid;
    private Label nameLabel;
    private TextBox nameTextBox;
    private Label priceLabel;
    private NumericUpDown priceUpDown;
    private Button createButton;
    private Button saveButton;
    private Label amountLabel;
    private NumericUpDown amountUpDown;
    private Button addStockButton;
    private Button roundsButton;
    private Label messageLabel;
}
