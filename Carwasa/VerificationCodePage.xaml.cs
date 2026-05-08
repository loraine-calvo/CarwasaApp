using Carwasa.Services;

namespace Carwasa;
public partial class VerificationCodePage : ContentPage
{
    private readonly string _expectedCode;
    private readonly string _email;
    private readonly bool _isPayment;

    public VerificationCodePage(string code, string email, bool isPayment = false)
    {
        InitializeComponent();
        _expectedCode = code;
        _email = email;
        _isPayment = isPayment;
        EmailLabel.Text = $"Code sent to {email}";
    }

    private async void OnBackClicked(object sender, EventArgs e)
        => await Navigation.PopAsync();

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

    private async void OnResendCodeClicked(object sender, EventArgs e)
    {
        await DisplayAlert("Resend", "A new code has been sent to your email.", "OK");
    }

    private async void OnVerifyClicked(object sender, EventArgs e)
    {
        string code = $"{Code1.Text}{Code2.Text}{Code3.Text}{Code4.Text}{Code5.Text}{Code6.Text}";
        if (code.Length < 6)
        {
            await DisplayAlert("Error", "Please enter the complete 6-digit code.", "OK");
            return;
        }

        VerifyButton.Text = string.Empty;
        VerifyButton.IsEnabled = false;
        LoadingOverlay.IsVisible = true;
        LoadingSpinner.IsRunning = true;

        await Task.Delay(1500);

        LoadingSpinner.IsRunning = false;
        LoadingOverlay.IsVisible = false;
        VerifyButton.Text = "Verify";
        VerifyButton.IsEnabled = true;

        if (code == _expectedCode)
        {
            if (_isPayment)
            {
                SessionService.HasPaid = true;
                await Navigation.PushAsync(new PaymentReciept());
            }
            else
            {
                await Shell.Current.GoToAsync("///MainPage");
            }
        }
        else
        {
            ErrorLabel.Text = "Invalid code. Please try again.";
            ErrorLabel.IsVisible = true;
        }
    }
}