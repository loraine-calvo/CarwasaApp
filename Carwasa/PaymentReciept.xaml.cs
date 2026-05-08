namespace Carwasa;

public partial class PaymentReciept : ContentPage
{
    public PaymentReciept()
    {
        InitializeComponent();
    }

    private async void OnDownloadReceiptClicked(object sender, EventArgs e)
    {
        await DisplayAlert("Download", "Receipt downloaded successfully.", "OK");
    }

    private async void OnShareReceiptClicked(object sender, EventArgs e)
    {
        await Share.Default.RequestAsync(new ShareTextRequest
        {
            Title = "Water Bill Receipt",
            Text = "Payment Successful!\nApril 2026 Bill\nAmount: ₱200.00\nTransaction ID: WTW2345678\nReference: WB-APR-2026-00124"
        });
    }

    private async void OnBackToHomeClicked(object sender, EventArgs e)
    {
        // Pop back to MainPage
        await Navigation.PopAsync();
    }
}