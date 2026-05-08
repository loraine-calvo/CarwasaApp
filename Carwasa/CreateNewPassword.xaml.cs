using Carwasa.Services;

namespace Carwasa;

[QueryProperty(nameof(Email), "email")]
public partial class CreateNewPasswordPage : ContentPage
{
    private readonly DatabaseService _db;
    public string Email { get; set; } = string.Empty;

    public CreateNewPasswordPage(DatabaseService db)
    {
        InitializeComponent();
        _db = db;
    }

    private async void OnBackClicked(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync("..");
    }

    private void OnTogglePassword1(object sender, EventArgs e)
    {
        PasswordEntry.IsPassword = !PasswordEntry.IsPassword;
        EyeIcon1.Text = PasswordEntry.IsPassword ? "Show" : "Hide";
    }

    private void OnTogglePassword2(object sender, EventArgs e)
    {
        ConfirmPasswordEntry.IsPassword = !ConfirmPasswordEntry.IsPassword;
        EyeIcon2.Text = ConfirmPasswordEntry.IsPassword ? "Show" : "Hide";
    }

    private async void OnSaveClicked(object sender, EventArgs e)
    {
        string password = PasswordEntry.Text ?? string.Empty;
        string confirm = ConfirmPasswordEntry.Text ?? string.Empty;

        if (string.IsNullOrEmpty(password) || string.IsNullOrEmpty(confirm))
        {
            await DisplayAlert("Error", "Please fill in both fields.", "OK");
            return;
        }

        if (password != confirm)
        {
            await DisplayAlert("Error", "Passwords do not match.", "OK");
            return;
        }

        if (password.Length < 6)
        {
            await DisplayAlert("Error", "Password must be at least 6 characters.", "OK");
            return;
        }

        // Save new password to SQLite
        bool updated = await _db.UpdatePasswordAsync(Email, password);

        if (updated)
        {
            DimOverlay.IsVisible = true;
            SuccessPopup.IsVisible = true;
            SaveButton.IsEnabled = false;
        }
        else
        {
            await DisplayAlert("Error", "Could not update password. Try again.", "OK");
        }
    }

    private async void OnSignInNowClicked(object sender, EventArgs e)
    {
        DimOverlay.IsVisible = false;
        SuccessPopup.IsVisible = false;
        await Shell.Current.GoToAsync("//SignInPage");
    }
}