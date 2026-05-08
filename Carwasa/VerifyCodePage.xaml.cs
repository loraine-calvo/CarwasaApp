using Carwasa.Services;
namespace Carwasa;

[QueryProperty(nameof(Email), "email")]
public partial class VerifyCodePage : ContentPage
{
    private readonly DatabaseService _db;
    public string Email { get; set; } = string.Empty;

    // Store the sent code (passed from ForgotPasswordPage)
    public static string SentCode { get; set; } = string.Empty;

    public VerifyCodePage(DatabaseService db)
    {
        InitializeComponent();
        _db = db;
    }

    private async void OnBackClicked(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync("..");
    }

    private void OnCodeChanged(object sender, TextChangedEventArgs e)
    {
        if (e.NewTextValue?.Length == 1)
        {
            if (sender == Code1) Code2.Focus();
            else if (sender == Code2) Code3.Focus();
            else if (sender == Code3) Code4.Focus();
            else if (sender == Code4) Code5.Focus();
            else if (sender == Code5) Code6.Focus();
        }
    }

    private async void OnVerifyClicked(object sender, EventArgs e)
    {
        string code = $"{Code1.Text}{Code2.Text}{Code3.Text}{Code4.Text}{Code5.Text}{Code6.Text}";

        if (code.Length < 6)
        {
            await DisplayAlert("Error", "Please enter the complete 6-digit code.", "OK");
            return;
        }

        // Show loading
        VerifyButton.Text = string.Empty;
        VerifyButton.IsEnabled = false;
        LoadingOverlay.IsVisible = true;
        LoadingSpinner.IsRunning = true;

        await Task.Delay(1500);

        // Verify code
        if (code == SentCode)
        {
            LoadingSpinner.IsRunning = false;
            LoadingOverlay.IsVisible = false;
            VerifyButton.Text = "Verify";
            VerifyButton.IsEnabled = true;
            await Shell.Current.GoToAsync($"CreateNewPasswordPage?email={Email}");
        }
        else
        {
            LoadingSpinner.IsRunning = false;
            LoadingOverlay.IsVisible = false;
            VerifyButton.Text = "Verify";
            VerifyButton.IsEnabled = true;
            await DisplayAlert("Error", "Invalid code. Please try again.", "OK");
        }
    }
}