using Carwasa.Services;

namespace Carwasa;

public partial class PaymentConfirmationModal : ContentPage
{
    private readonly EmailService _emailService = new();
    private string _generatedOtp = "";

    public PaymentConfirmationModal()
    {
        InitializeComponent();
    }

    private void OnBackdropTapped(object sender, EventArgs e)
    {
        if (ProceedButton.IsEnabled)
            Navigation.PopModalAsync(false);
    }

    private void OnCancelClicked(object sender, EventArgs e) =>
        Navigation.PopModalAsync(false);

    private async void OnProceedClicked(object sender, EventArgs e)
    {
        // Lock buttons, show loading
        ProceedButton.IsEnabled = false;
        CancelButton.IsEnabled = false;
        LoadingView.IsVisible = true;

        // Generate a 4-digit OTP
        _generatedOtp = new Random().Next(1000, 9999).ToString();

        string email = SessionService.CurrentUser?.Email ?? "";
        bool sent = await _emailService.SendPaymentOtpAsync(email, _generatedOtp);

        LoadingView.IsVisible = false;
        ProceedButton.IsEnabled = true;
        CancelButton.IsEnabled = true;

        if (!sent)
        {
            await DisplayAlert("Error",
                "Failed to send verification code.\nPlease check your connection and try again.",
                "OK");
            return;
        }

        // Push OTP modal
        var otpModal = new OtpModal(
            onContinue: async (inputOtp) =>
            {
                bool valid = inputOtp.Trim() == _generatedOtp;

                if (!valid) return false;   // OtpModal shows error & restores input

                // Pop OtpModal → pop this modal → go to receipt
                await Navigation.PopModalAsync(false);
                await Navigation.PopModalAsync(false);

                SessionService.HasPaid = true;
                await Shell.Current.GoToAsync("///PaymentReceiptPage");
                return true;
            },
            onCancel: async () =>
            {
                await Navigation.PopModalAsync(false);
            }
        );

        await Navigation.PushModalAsync(otpModal, false);
    }
}