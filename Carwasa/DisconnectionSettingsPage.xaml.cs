using Carwasa.Services;

namespace Carwasa;

public partial class DisconnectionSettingsPage : ContentPage
{
    private const double FlyoutWidth = 270;
    private readonly DatabaseService _db;

    // Must match EXACTLY the filename in Resources/Raw
    private const string FormFileName = "DisconnectionForm.pdf";

    // 🚩 GI-DELETE ANG MANUAL OBJECT DECLARATIONS (LogoutDialog, LabelHome, etc.)
    // Kay automatic na ni silang gi-handle sa InitializeComponent() basta naay x:Name sa XAML.

    public DisconnectionSettingsPage(DatabaseService db)
    {
        InitializeComponent();
        _db = db;
    }

    // ── BACK ──────────────────────────────────────────────────────
    private async void OnBackTapped(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync("///SettingsPage");
    }

    // ── DOWNLOAD ──────────────────────────────────────────────────
    private async void OnDownloadClicked(object sender, EventArgs e)
    {
        try
        {
            using var stream = await FileSystem.Current.OpenAppPackageFileAsync(FormFileName);

            if (stream == null)
            {
                await DisplayAlert("Error", "Form file not found in app package.", "OK");
                return;
            }

            var documentsPath = FileSystem.CacheDirectory; // Mas maayo gamiton ang Cache para sa temporary opening
            var destPath = Path.Combine(documentsPath, FormFileName);

            using (var fileStream = File.Create(destPath))
            {
                await stream.CopyToAsync(fileStream);
            }

            await Launcher.Default.OpenAsync(new OpenFileRequest
            {
                File = new ReadOnlyFile(destPath)
            });
        }
        catch (Exception ex)
        {
            await DisplayAlert("Error", $"Download failed.\n{ex.Message}", "OK");
        }
    }

    // ── UPLOAD ────────────────────────────────────────────────────
    private async void OnUploadClicked(object sender, EventArgs e)
    {
        try
        {
            var options = new PickOptions
            {
                PickerTitle = "Select Filled Disconnection Form",
                FileTypes = new FilePickerFileType(new Dictionary<DevicePlatform, IEnumerable<string>>
                {
                    { DevicePlatform.Android, new[] { "application/pdf", "image/*" } },
                    { DevicePlatform.iOS, new[] { "public.pdf", "public.image" } },
                    { DevicePlatform.WinUI, new[] { ".pdf", ".png", ".jpg", ".jpeg" } },
                })
            };

            var result = await FilePicker.Default.PickAsync(options);
            if (result != null)
            {
                await DisplayAlert("Success", $"'{result.FileName}' selected and ready to upload.", "OK");
            }
        }
        catch (Exception ex)
        {
            await DisplayAlert("Error", $"Could not open file picker.\n{ex.Message}", "OK");
        }
    }

    // ── FLYOUT MENU ───────────────────────────────────────────────
    private async void OnMenuTapped(object sender, EventArgs e)
    {
        if (FlyoutUserNameLabel != null)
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

    private async void OnViewProfileTapped(object sender, EventArgs e)
    {
        await CloseFlyout();
        await Shell.Current.GoToAsync("ProfilePage");
    }

    private async void OnFlyoutSettingsTapped(object sender, EventArgs e)
    {
        await CloseFlyout();
        await Shell.Current.GoToAsync("///SettingsPage");
    }

    // ── LOGOUT ────────────────────────────────────────────────────
    private void OnLogoutTapped(object sender, EventArgs e) => LogoutDialog.IsVisible = true;
    private void OnLogoutCancelTapped(object sender, EventArgs e) => LogoutDialog.IsVisible = false;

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
        if (string.IsNullOrEmpty(tab)) return;

        // I-reset ang tanang labels sa default color/style
        ResetTabStyles();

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

    private void ResetTabStyles()
    {
        var defaultColor = Color.FromArgb("#888888");

        // Siguroa nga kini nga mga names naay x:Name sa imong XAML file
        LabelHome.TextColor = defaultColor;
        LabelUsage.TextColor = defaultColor;
        LabelHistory.TextColor = defaultColor;
        LabelServices.TextColor = defaultColor;

        LabelHome.FontAttributes = FontAttributes.None;
        LabelUsage.FontAttributes = FontAttributes.None;
        LabelHistory.FontAttributes = FontAttributes.None;
        LabelServices.FontAttributes = FontAttributes.None;
    }
}