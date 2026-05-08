using Carwasa.Services;

namespace Carwasa;

public partial class ChangePasswordPage : ContentPage
{
    private const double FlyoutWidth = 270;
    // Gihimo kining readonly aron mawala ang warning
    private readonly DatabaseService _db;

    public ChangePasswordPage(DatabaseService db)
    {
        InitializeComponent();
        _db = db;
    }

    private async void OnBackClicked(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync("..");
    }

    private async void OnMenuTapped(object sender, EventArgs e)
    {
        FlyoutUserNameLabel.Text = SessionService.CurrentUser?.FullName ?? "Guest";
        FlyoutOverlay.IsVisible = true;
        await FlyoutPanel.TranslateTo(0, 0, 260, Easing.CubicOut);
    }

    private async void OnOverlayTapped(object sender, EventArgs e) => await CloseFlyout();

    private async Task CloseFlyout()
    {
        await FlyoutPanel.TranslateTo(FlyoutWidth, 0, 220, Easing.CubicIn);
        FlyoutOverlay.IsVisible = false;
    }

    private async void OnSaveChangesClicked(object sender, EventArgs e)
    {
        // Validation logic pabilin...
        string currentPassword = CurrentPasswordEntry.Text?.Trim() ?? string.Empty;
        string newPassword = NewPasswordEntry.Text?.Trim() ?? string.Empty;
        string confirmPassword = ConfirmPasswordEntry.Text?.Trim() ?? string.Empty;

        if (SessionService.CurrentUser == null)
        {
            await DisplayAlert("Error", "Session expired.", "OK");
            await Shell.Current.GoToAsync("///SignInPage");
            return;
        }

        if (string.IsNullOrWhiteSpace(currentPassword) || string.IsNullOrWhiteSpace(newPassword))
        {
            await DisplayAlert("Error", "Please fill in all fields.", "OK");
            return;
        }

        if (newPassword.Length < 6)
        {
            await DisplayAlert("Error", "New password must be at least 6 characters.", "OK");
            return;
        }

        if (newPassword != confirmPassword)
        {
            await DisplayAlert("Error", "Passwords do not match.", "OK");
            return;
        }

        bool isCorrect = await _db.VerifyCurrentPasswordAsync(SessionService.CurrentUser.Email, currentPassword);
        if (!isCorrect)
        {
            await DisplayAlert("Error", "Current password is incorrect.", "OK");
            return;
        }

        bool updated = await _db.UpdatePasswordAsync(SessionService.CurrentUser.Email, newPassword);
        if (updated)
        {
            await DisplayAlert("Success", "Password updated successfully.", "OK");
            CurrentPasswordEntry.Text = NewPasswordEntry.Text = ConfirmPasswordEntry.Text = string.Empty;
            await Shell.Current.GoToAsync("..");
        }
    }

    // Gidugang kini para mawala ang ambiguity sa XAML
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

    private void OnLogoutTapped(object sender, EventArgs e) => LogoutDialog.IsVisible = true;
    private void OnLogoutCancelTapped(object sender, EventArgs e) => LogoutDialog.IsVisible = false;

    private async void OnLogoutContinueTapped(object sender, EventArgs e)
    {
        LogoutDialog.IsVisible = false;
        await CloseFlyout();
        SessionService.CurrentUser = null;
        await Shell.Current.GoToAsync("///SignInPage");
    }

    private async void OnTabTapped(object sender, TappedEventArgs e)
    {
        var tab = e.Parameter?.ToString();
        if (!string.IsNullOrEmpty(tab))
            await Shell.Current.GoToAsync($"///{tab}Page");
    }
}