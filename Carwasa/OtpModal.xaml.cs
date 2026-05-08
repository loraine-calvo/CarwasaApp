namespace Carwasa;

public partial class OtpModal : ContentPage
{
    // onContinue returns true = valid, false = invalid OTP
    private readonly Func<string, Task<bool>> _onContinue;
    private readonly Func<Task> _onCancel;

    public OtpModal(Func<string, Task<bool>> onContinue, Func<Task> onCancel)
    {
        InitializeComponent();
        _onContinue = onContinue;
        _onCancel = onCancel;
    }

    // Auto-advance between boxes
    private void OnOtp1Changed(object sender, TextChangedEventArgs e)
    {
        if (!string.IsNullOrEmpty(e.NewTextValue)) Otp2.Focus();
    }
    private void OnOtp2Changed(object sender, TextChangedEventArgs e)
    {
        if (!string.IsNullOrEmpty(e.NewTextValue)) Otp3.Focus();
    }
    private void OnOtp3Changed(object sender, TextChangedEventArgs e)
    {
        if (!string.IsNullOrEmpty(e.NewTextValue)) Otp4.Focus();
    }

    private async void OnContinueClicked(object sender, EventArgs e)
    {
        string otp = $"{Otp1.Text}{Otp2.Text}{Otp3.Text}{Otp4.Text}";

        if (otp.Length < 4)
        {
            await DisplayAlert("Incomplete", "Please enter the complete 4-digit code.", "OK");
            return;
        }

        // Switch to loading view
        OtpInputView.IsVisible = false;
        CheckingView.IsVisible = true;

        bool valid = await _onContinue.Invoke(otp);

        if (!valid)
        {
            // Restore input view and show error
            CheckingView.IsVisible = false;
            OtpInputView.IsVisible = true;

            Otp1.Text = Otp2.Text = Otp3.Text = Otp4.Text = "";
            Otp1.Focus();

            await DisplayAlert("Invalid Code",
                "The code you entered is incorrect. Please try again.", "OK");
        }
        // If valid, PaymentConfirmationModal's callback handles navigation
    }

    private async void OnCancelClicked(object sender, EventArgs e) =>
        await _onCancel.Invoke();
}