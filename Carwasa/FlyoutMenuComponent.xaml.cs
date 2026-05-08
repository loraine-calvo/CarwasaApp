using Carwasa.Services;

namespace Carwasa.Components;
public partial class FlyoutMenuComponent : ContentView
{
    private readonly DatabaseService _db;
    private Page _parentPage;
    public FlyoutMenuComponent(DatabaseService db, Page parentPage)
    {
        InitializeComponent();
        _db = db;
        _parentPage = parentPage;
        IsVisible = false;
        InputTransparent = true;
        CascadeInputTransparent = true;
    }
    public async void OpenMenu()
    {
        // Reflects the logged-in user's full name
        UserNameLabel.Text = SessionService.CurrentUser?.FullName ?? "Guest";

        IsVisible = true;
        InputTransparent = false;
        CascadeInputTransparent = false;
        OverlayDim.IsVisible = true;
        OverlayDim.Opacity = 0;
        await Task.WhenAll(
            OverlayDim.FadeTo(0.5, 250),
            MenuBorder.TranslateTo(0, 0, 300, Easing.CubicOut)
        );
    }
    private async Task CloseMenuInternal()
    {
        await Task.WhenAll(
            MenuBorder.TranslateTo(260, 0, 250, Easing.CubicIn),
            OverlayDim.FadeTo(0, 200)
        );
        OverlayDim.IsVisible = false;
        LogoutPopup.IsVisible = false;
        IsVisible = false;
        InputTransparent = true;
        CascadeInputTransparent = true;
    }
    private async void OnCloseTapped(object sender, EventArgs e)
    {
        await CloseMenuInternal();
    }
    private async void OnViewProfileTapped(object sender, EventArgs e)
    {

        await Shell.Current.GoToAsync(nameof(ProfilePage));
    }
    private void OnLogoutClicked(object sender, EventArgs e)
    {
        LogoutPopup.IsVisible = true;
    }
    private void OnCancelLogout(object sender, EventArgs e)
    {
        LogoutPopup.IsVisible = false;
    }
    private async void OnSettingsClicked(object sender, EventArgs e)
    {
        await CloseMenuInternal();
        await _parentPage.Navigation.PushAsync(new SettingsPage(_db));
    }
    private async void OnConfirmLogout(object sender, EventArgs e)
    {
        LogoutPopup.IsVisible = false;
        await CloseMenuInternal();
        SessionService.CurrentUser = null;
        SessionService.HasPaid = false;
        await _parentPage.Navigation.PopToRootAsync();
    }
}