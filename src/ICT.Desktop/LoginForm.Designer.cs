namespace ICT.Desktop;

partial class LoginForm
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
        emailLabel = new Label();
        emailTextBox = new TextBox();
        passwordLabel = new Label();
        passwordTextBox = new TextBox();
        loginButton = new Button();
        messageLabel = new Label();
        SuspendLayout();
        emailLabel.AutoSize = true;
        emailLabel.Location = new Point(12, 18);
        emailLabel.Name = "emailLabel";
        emailLabel.Size = new Size(44, 15);
        emailLabel.TabIndex = 0;
        emailLabel.Text = "E-mail:";
        emailTextBox.Location = new Point(115, 15);
        emailTextBox.Name = "emailTextBox";
        emailTextBox.Size = new Size(200, 23);
        emailTextBox.TabIndex = 1;
        passwordLabel.AutoSize = true;
        passwordLabel.Location = new Point(12, 52);
        passwordLabel.Name = "passwordLabel";
        passwordLabel.Size = new Size(76, 15);
        passwordLabel.TabIndex = 2;
        passwordLabel.Text = "Adgangskode:";
        passwordTextBox.Location = new Point(115, 49);
        passwordTextBox.Name = "passwordTextBox";
        passwordTextBox.Size = new Size(200, 23);
        passwordTextBox.TabIndex = 3;
        passwordTextBox.UseSystemPasswordChar = true;
        loginButton.Location = new Point(115, 84);
        loginButton.Name = "loginButton";
        loginButton.Size = new Size(100, 29);
        loginButton.TabIndex = 4;
        loginButton.Text = "Log ind";
        loginButton.UseVisualStyleBackColor = true;
        loginButton.Click += loginButton_Click;
        messageLabel.AutoSize = true;
        messageLabel.Location = new Point(12, 126);
        messageLabel.Name = "messageLabel";
        messageLabel.Size = new Size(0, 15);
        messageLabel.TabIndex = 5;
        AcceptButton = loginButton;
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(345, 155);
        Controls.Add(messageLabel);
        Controls.Add(loginButton);
        Controls.Add(passwordTextBox);
        Controls.Add(passwordLabel);
        Controls.Add(emailTextBox);
        Controls.Add(emailLabel);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        Name = "LoginForm";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Log ind";
        ResumeLayout(false);
        PerformLayout();
    }

    private Label emailLabel;
    private TextBox emailTextBox;
    private Label passwordLabel;
    private TextBox passwordTextBox;
    private Button loginButton;
    private Label messageLabel;
}
