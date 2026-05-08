using Carwasa.Services;

namespace Carwasa;

public partial class MainPage : ContentPage
{
    private const double FlyoutWidth = 270;
    private readonly DatabaseService _db;

    public MainPage(DatabaseService db)
    {
        InitializeComponent();
        _db = db;
    }

    // ── FLYOUT MENU ──────────────────────────────────────────────
    private async void OnMenuTapped(object sender, EventArgs e)
    {
        FlyoutUserNameLabel.Text = SessionService.CurrentUser?.FullName ?? "Guest";
        FlyoutOverlay.IsVisible = true;
        await FlyoutPanel.TranslateTo(0, 0, 260, Easing.CubicOut);
    }

    private async void OnOverlayTapped(object sender, EventArgs e) =>
        await CloseFlyout();

    private async Task CloseFlyout()
    {
        await FlyoutPanel.TranslateTo(FlyoutWidth, 0, 220, Easing.CubicIn);
        FlyoutOverlay.IsVisible = false;
    }

    private async void OnViewProfileTapped(object sender, EventArgs e)
    {
        await CloseFlyout();
        await Shell.Current.GoToAsync("///ProfilePage");
    }

    private async void OnFlyoutSettingsTapped(object sender, EventArgs e)
    {
        await CloseFlyout();
        await Shell.Current.GoToAsync("///SettingsPage");
    }

    // ── LOGOUT ───────────────────────────────────────────────────
    private void OnLogoutTapped(object sender, EventArgs e)
    {
        LogoutDialog.IsVisible = true;
    }

    private void OnLogoutCancelTapped(object sender, EventArgs e)
    {
        LogoutDialog.IsVisible = false;
    }

    private async void OnLogoutContinueTapped(object sender, EventArgs e)
    {
        LogoutDialog.IsVisible = false;
        await CloseFlyout();
        SessionService.CurrentUser = null;
        SessionService.HasPaid = false;
        await Shell.Current.GoToAsync("///SignInPage");
    }

    // ── PAY NOW ───────────────────────────────────────────────────
    private async void OnPayNowClicked(object sender, EventArgs e)
    {
        // Just push the confirmation modal — it handles
        // OTP sending, verification, and receipt navigation internally
        await Navigation.PushModalAsync(new PaymentConfirmationModal(), false);
    }

    // ── BOTTOM TAB BAR ───────────────────────────────────────────
    private async void OnTabTapped(object sender, TappedEventArgs e)
    {
        var tab = e.Parameter?.ToString();

        LabelHome.TextColor = Color.FromArgb("#888888");
        LabelUsage.TextColor = Color.FromArgb("#888888");
        LabelHistory.TextColor = Color.FromArgb("#888888");
        LabelServices.TextColor = Color.FromArgb("#888888");

        LabelHome.FontAttributes = FontAttributes.None;
        LabelUsage.FontAttributes = FontAttributes.None;
        LabelHistory.FontAttributes = FontAttributes.None;
        LabelServices.FontAttributes = FontAttributes.None;

        switch (tab)
        {
            case "Home":
                LabelHome.TextColor = Color.FromArgb("#00AEEF");
                LabelHome.FontAttributes = FontAttributes.Bold;
                await Shell.Current.GoToAsync("///MainPage");
                break;
            case "Usage":
                LabelUsage.TextColor = Color.FromArgb("#00AEEF");
                LabelUsage.FontAttributes = FontAttributes.Bold;
                await Shell.Current.GoToAsync("///UsagePage");
                break;
            case "History":
                LabelHistory.TextColor = Color.FromArgb("#00AEEF");
                LabelHistory.FontAttributes = FontAttributes.Bold;
                await Shell.Current.GoToAsync("///HistoryPage");
                break;
            case "Services":
                LabelServices.TextColor = Color.FromArgb("#00AEEF");
                LabelServices.FontAttributes = FontAttributes.Bold;
                await Shell.Current.GoToAsync("///ServicesPage");
                break;
        }
    }
}