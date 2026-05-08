using Carwasa.Services;

namespace Carwasa;

public partial class RegisterPage : ContentPage
{
    private readonly DatabaseService _db;

    private const string IconShow = "eye_show.png";
    private const string IconHide = "eye_hide.png";

    public RegisterPage(DatabaseService db)
    {
        InitializeComponent();
        _db = db;
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        ClearFields();
    }

    private void ClearErrors()
    {
        FullNameError.IsVisible = false;
        UsernameError.IsVisible = false;
        EmailError.IsVisible = false;
        PasswordError.IsVisible = false;
        ConfirmPasswordError.IsVisible = false;
    }

    private void ClearFields()
    {
        FullNameEntry.Text = "";
        UsernameEntry.Text = "";
        EmailEntry.Text = "";
        PasswordEntry.Text = "";
        ConfirmPasswordEntry.Text = "";

        // Reset both password fields to hidden (dots) with closed eye
        PasswordEntry.IsPassword = true;
        ConfirmPasswordEntry.IsPassword = true;
        EyeToggleImage.Source = IconHide;
        EyeToggleImage2.Source = IconHide;

        ClearErrors();
    }

    private bool ValidateInputs(string fullName, string username, string email, string password, string confirmPassword)
    {
        bool isValid = true;

        if (string.IsNullOrWhiteSpace(fullName))
        {
            FullNameError.Text = "Full name is required.";
            FullNameError.IsVisible = true;
            isValid = false;
        }

        if (string.IsNullOrWhiteSpace(username))
        {
            UsernameError.Text = "Username is required.";
            UsernameError.IsVisible = true;
            isValid = false;
        }
        else if (username.Length < 4)
        {
            UsernameError.Text = "Username must be at least 4 characters.";
            UsernameError.IsVisible = true;
            isValid = false;
        }
        else if (username.Contains(" "))
        {
            UsernameError.Text = "Username must not contain spaces.";
            UsernameError.IsVisible = true;
            isValid = false;
        }

        if (string.IsNullOrWhiteSpace(email))
        {
            EmailError.Text = "Email is required.";
            EmailError.IsVisible = true;
            isValid = false;
        }
        else if (!email.Contains("@") || !email.Contains("."))
        {
            EmailError.Text = "Please enter a valid email (e.g. yourname@gmail.com).";
            EmailError.IsVisible = true;
            isValid = false;
        }

        if (string.IsNullOrWhiteSpace(password))
        {
            PasswordError.Text = "Password is required.";
            PasswordError.IsVisible = true;
            isValid = false;
        }
        else if (password.Length < 6)
        {
            PasswordError.Text = "Password must be at least 6 characters.";
            PasswordError.IsVisible = true;
            isValid = false;
        }

        if (string.IsNullOrWhiteSpace(confirmPassword))
        {
            ConfirmPasswordError.Text = "Please confirm your password.";
            ConfirmPasswordError.IsVisible = true;
            isValid = false;
        }
        else if (password != confirmPassword)
        {
            ConfirmPasswordError.Text = "Passwords do not match.";
            ConfirmPasswordError.IsVisible = true;
            isValid = false;
        }

        return isValid;
    }

    private async void OnSignUpClicked(object sender, EventArgs e)
    {
        ClearErrors();

        string fullName = FullNameEntry.Text?.Trim() ?? "";
        string username = UsernameEntry.Text?.Trim() ?? "";
        string email = EmailEntry.Text?.Trim() ?? "";
        string password = PasswordEntry.Text ?? "";
        string confirmPassword = ConfirmPasswordEntry.Text ?? "";

        if (!ValidateInputs(fullName, username, email, password, confirmPassword))
            return;

        try
        {
            var (success, message) = await _db.RegisterAsync(fullName, username, email, password);

            if (success)
            {
                await DisplayAlert("Success", "Account created! Please sign in.", "OK");
                await Shell.Current.GoToAsync("//SignInPage");
            }
            else
            {
                await DisplayAlert("Failed", message, "OK");
            }
        }
        catch (Exception ex)
        {
            await DisplayAlert("Error", $"Could not save to database.\n{ex.Message}", "OK");
        }
    }

    private void OnTogglePassword(object sender, EventArgs e)
    {
        PasswordEntry.IsPassword = !PasswordEntry.IsPassword;
        // Closed eye = dots, Open eye = visible text
        EyeToggleImage.Source = PasswordEntry.IsPassword ? IconHide : IconShow;
    }

    private void OnToggleConfirmPassword(object sender, EventArgs e)
    {
        ConfirmPasswordEntry.IsPassword = !ConfirmPasswordEntry.IsPassword;
        // Closed eye = dots, Open eye = visible text
        EyeToggleImage2.Source = ConfirmPasswordEntry.IsPassword ? IconHide : IconShow;
    }

    private async void OnBackClicked(object sender, EventArgs e) =>
        await Shell.Current.GoToAsync("//SignInPage");

    private async void OnSignInTapped(object sender, EventArgs e) =>
        await Shell.Current.GoToAsync("//SignInPage");

    private async void OnGoogleSignUpClicked(object sender, EventArgs e) =>
        await DisplayAlert("Google Sign Up", "Google sign up coming soon.", "OK");
}