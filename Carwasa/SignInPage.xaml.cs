using Carwasa.Services;

namespace Carwasa;

public partial class SignInPage : ContentPage
{
    private readonly DatabaseService _db;

    private const string IconShow = "eye_show.png";
    private const string IconHide = "eye_hide.png";

    public SignInPage(DatabaseService db)
    {
        InitializeComponent();
        _db = db;
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        UsernameEntry.Text = string.Empty;
        PasswordEntry.Text = string.Empty;

        // Start hidden (dots) → show closed eye
        PasswordEntry.IsPassword = true;
        EyeToggleImage.Source = IconHide;
    }

    private void OnTogglePassword(object sender, EventArgs e)
    {
        PasswordEntry.IsPassword = !PasswordEntry.IsPassword;

        // Closed eye = dots, Open eye = visible text
        EyeToggleImage.Source = PasswordEntry.IsPassword ? IconHide : IconShow;
    }

    private async void OnSignInClicked(object sender, EventArgs e)
    {
        string username = UsernameEntry.Text?.Trim() ?? "";
        string password = PasswordEntry.Text ?? "";

        if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
        {
            await DisplayAlert("Error", "Please enter your username and password.", "OK");
            return;
        }

        try
        {
            var user = await _db.LoginAsync(username, password);

            if (user != null)
                await Shell.Current.GoToAsync("//MainPage");
            else
                await DisplayAlert("Failed", "Invalid username or password.", "OK");
        }
        catch (Exception ex)
        {
            await DisplayAlert("Error", ex.Message, "OK");
        }
    }

    private async void OnBackClicked(object sender, EventArgs e) =>
        await Shell.Current.GoToAsync("//OnboardingPage");

    private async void OnForgotPasswordTapped(object sender, EventArgs e) =>
        await Shell.Current.GoToAsync("//ForgotPasswordPage");

    private async void OnSignUpTapped(object sender, EventArgs e) =>
        await Shell.Current.GoToAsync("//RegisterPage");

    private async void OnGoogleSignInClicked(object sender, EventArgs e) =>
        await DisplayAlert("Google Sign In", "Google sign in coming soon.", "OK");
}