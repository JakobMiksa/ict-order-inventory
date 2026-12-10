namespace ICT.Desktop;

partial class RoundForm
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
        roundsGrid = new DataGridView();
        startLabel = new Label();
        startPicker = new DateTimePicker();
        deadlineLabel = new Label();
        deadlinePicker = new DateTimePicker();
        createButton = new Button();
        closeButton = new Button();
        messageLabel = new Label();
        ((System.ComponentModel.ISupportInitialize)roundsGrid).BeginInit();
        SuspendLayout();
        roundsGrid.AllowUserToAddRows = false;
        roundsGrid.AllowUserToDeleteRows = false;
        roundsGrid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        roundsGrid.Location = new Point(12, 12);
        roundsGrid.MultiSelect = false;
        roundsGrid.Name = "roundsGrid";
        roundsGrid.ReadOnly = true;
        roundsGrid.RowHeadersVisible = false;
        roundsGrid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        roundsGrid.Size = new Size(460, 200);
        roundsGrid.TabIndex = 0;
        startLabel.AutoSize = true;
        startLabel.Location = new Point(12, 230);
        startLabel.Name = "startLabel";
        startLabel.Size = new Size(34, 15);
        startLabel.TabIndex = 1;
        startLabel.Text = "Start:";
        startPicker.CustomFormat = "dd-MM-yyyy HH:mm";
        startPicker.Format = DateTimePickerFormat.Custom;
        startPicker.Location = new Point(60, 227);
        startPicker.Name = "startPicker";
        startPicker.Size = new Size(150, 23);
        startPicker.TabIndex = 2;
        deadlineLabel.AutoSize = true;
        deadlineLabel.Location = new Point(230, 230);
        deadlineLabel.Name = "deadlineLabel";
        deadlineLabel.Size = new Size(32, 15);
        deadlineLabel.TabIndex = 3;
        deadlineLabel.Text = "Frist:";
        deadlinePicker.CustomFormat = "dd-MM-yyyy HH:mm";
        deadlinePicker.Format = DateTimePickerFormat.Custom;
        deadlinePicker.Location = new Point(270, 227);
        deadlinePicker.Name = "deadlinePicker";
        deadlinePicker.Size = new Size(150, 23);
        deadlinePicker.TabIndex = 4;
        createButton.Location = new Point(12, 264);
        createButton.Name = "createButton";
        createButton.Size = new Size(120, 29);
        createButton.TabIndex = 5;
        createButton.Text = "Opret runde";
        createButton.UseVisualStyleBackColor = true;
        createButton.Click += createButton_Click;
        closeButton.Location = new Point(140, 264);
        closeButton.Name = "closeButton";
        closeButton.Size = new Size(150, 29);
        closeButton.TabIndex = 6;
        closeButton.Text = "Luk valgt runde nu";
        closeButton.UseVisualStyleBackColor = true;
        closeButton.Click += closeButton_Click;
        messageLabel.AutoSize = true;
        messageLabel.Location = new Point(12, 310);
        messageLabel.Name = "messageLabel";
        messageLabel.Size = new Size(0, 15);
        messageLabel.TabIndex = 7;
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(484, 341);
        Controls.Add(messageLabel);
        Controls.Add(closeButton);
        Controls.Add(createButton);
        Controls.Add(deadlinePicker);
        Controls.Add(deadlineLabel);
        Controls.Add(startPicker);
        Controls.Add(startLabel);
        Controls.Add(roundsGrid);
        Name = "RoundForm";
        Text = "Bestillingsrunder";
        Load += RoundForm_Load;
        ((System.ComponentModel.ISupportInitialize)roundsGrid).EndInit();
        ResumeLayout(false);
        PerformLayout();
    }

    private DataGridView roundsGrid;
    private Label startLabel;
    private DateTimePicker startPicker;
    private Label deadlineLabel;
    private DateTimePicker deadlinePicker;
    private Button createButton;
    private Button closeButton;
    private Label messageLabel;
}
