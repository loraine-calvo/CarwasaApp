using Carwasa.Services;


namespace Carwasa;

public partial class NotificationPage : ContentPage
{
    private const double FlyoutWidth = 270;
    private readonly DatabaseService _db;

    // Tracks the currently selected alert day (0 = none selected)
    private int _selectedAlertDays = 0;

    public NotificationPage(DatabaseService db)
    {
        InitializeComponent();
        _db = db;
    }

    // ── BACK ──────────────────────────────────────────────────────
    private async void OnBackTapped(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync("///SettingsPage");
    }

    // ── NOTIFICATION ALERT POPUP ──────────────────────────────────
    private async void OnNotificationAlertTapped(object sender, EventArgs e)
    {
        AlertOverlay.IsVisible = true;
        await AlertPanel.TranslateTo(0, 0, 280, Easing.CubicOut);
    }

    private async void OnAlertOverlayTapped(object sender, EventArgs e)
    {
        await CloseAlertPanel();
    }

    private async Task CloseAlertPanel()
    {
        await AlertPanel.TranslateTo(0, 400, 240, Easing.CubicIn);
        AlertOverlay.IsVisible = false;
    }

    private void OnAlertOptionTapped(object sender, TappedEventArgs e)
    {
        if (int.TryParse(e.Parameter?.ToString(), out int days))
        {
            _selectedAlertDays = days;
            UpdateRadioButtons();
        }
    }

    private void UpdateRadioButtons()
    {
        // Reset all to empty
        Radio1Day.BackgroundColor = Colors.Transparent;
        Radio3Days.BackgroundColor = Colors.Transparent;
        Radio7Days.BackgroundColor = Colors.Transparent;

        // Fill the selected one
        var filled = Color.FromArgb("#00AEEF");
        switch (_selectedAlertDays)
        {
            case 1: Radio1Day.BackgroundColor = filled; break;
            case 3: Radio3Days.BackgroundColor = filled; break;
            case 7: Radio7Days.BackgroundColor = filled; break;
        }
    }

    private async void OnSaveAlertClicked(object sender, EventArgs e)
    {
        if (_selectedAlertDays == 0)
        {
            await DisplayAlert("No Selection", "Please select an alert interval.", "OK");
            return;
        }

        await CloseAlertPanel();
        await DisplayAlert(
            "Saved",
            $"You will be notified {_selectedAlertDays} day(s) before your bill is due.",
            "OK");
    }

    // ── FLYOUT MENU ───────────────────────────────────────────────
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
        await Shell.Current.GoToAsync(nameof(ProfilePage));
    }

    private async void OnFlyoutSettingsTapped(object sender, EventArgs e)
    {
        await CloseFlyout();
        await Shell.Current.GoToAsync("///SettingsPage");
    }

    // ── LOGOUT ────────────────────────────────────────────────────
    private void OnLogoutTapped(object sender, EventArgs e) =>
        LogoutDialog.IsVisible = true;

    private void OnLogoutCancelTapped(object sender, EventArgs e) =>
        LogoutDialog.IsVisible = false;

    private async void OnLogoutContinueTapped(object sender, EventArgs e)
    {
        LogoutDialog.IsVisible = false;
        await CloseFlyout();
        SessionService.CurrentUser = null;
        SessionService.HasPaid = false;
        await Shell.Current.GoToAsync("///SignInPage");
    }

    // ── BOTTOM TAB BAR ────────────────────────────────────────────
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