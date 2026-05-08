using Carwasa.Services;

namespace Carwasa;

public partial class ForgotPasswordPage : ContentPage
{
    private readonly DatabaseService _db;
    private readonly EmailService _email;
    private string _sentCode = "";
    private string _userEmail = "";

    public ForgotPasswordPage(DatabaseService db, EmailService email)
    {
        InitializeComponent();
        _db = db;
        _email = email;
    }

    private async void OnBackClicked(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync("//SignInPage");
    }

    private async void OnSendClicked(object sender, EventArgs e)
    {
        string email = EmailEntry.Text?.Trim() ?? "";

        // Basic validation
        if (string.IsNullOrWhiteSpace(email))
        {
            await DisplayAlert("Error", "Please enter your email address.", "OK");
            return;
        }

        if (!email.Contains('@') || !email.Contains('.'))
        {
            await DisplayAlert("Error", "Please enter a valid email address.", "OK");
            return;
        }

        // Check if email exists in the database
        bool exists = await _db.EmailExistsAsync(email);
        if (!exists)
        {
            await DisplayAlert("Error", "Email not found. Please check and try again.", "OK");
            return;
        }

        // Generate 6-digit verification code
        _sentCode = new Random().Next(100000, 999999).ToString();
        _userEmail = email;

        // Send the code via EmailService
        bool sent = await _email.SendVerificationCodeAsync(email, _sentCode);
        if (sent)
        {
            await DisplayAlert("Success", $"Code sent to {email}. Check your inbox!", "OK");

            // Ensure VerifyCodePage has a static property SentCode or use QueryParameters
            // Recommended: Use Shell navigation parameters
            await Shell.Current.GoToAsync($"VerifyCodePage?email={_userEmail}&code={_sentCode}");
        }
        else
        {
            await DisplayAlert("Error", "Failed to send email. Please try again.", "OK");
        }
    }
}