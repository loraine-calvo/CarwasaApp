using Microsoft.Extensions.Logging;
using Carwasa.Services;
using Carwasa.Components;

namespace Carwasa;

public static class MauiProgram
{
    public static MauiApp CreateMauiApp()
    {
        var builder = MauiApp.CreateBuilder();
        builder
            .UseMauiApp<App>()
            .ConfigureFonts(fonts =>
            {
                fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
            });

        // 1. Services (Singletons)
        builder.Services.AddSingleton<DatabaseService>();
        builder.Services.AddSingleton<EmailService>();

        // 2. Auth Flow Pages (Transient)
        builder.Services.AddTransient<SplashPage>();
        builder.Services.AddTransient<SignInPage>();
        builder.Services.AddTransient<RegisterPage>();
        builder.Services.AddTransient<OnboardingPage>();
        builder.Services.AddTransient<ForgotPasswordPage>();
        builder.Services.AddTransient<VerifyCodePage>();
        builder.Services.AddTransient<CreateNewPasswordPage>();

        // 3. Main App Pages (Transient)
        builder.Services.AddTransient<MainPage>();
        builder.Services.AddTransient<ProfilePage>();
        builder.Services.AddTransient<SettingsPage>();
        builder.Services.AddTransient<HistoryPage>();
        builder.Services.AddTransient<Usage>();
        builder.Services.AddTransient<NotificationPage>();
        builder.Services.AddTransient<ChangePasswordPage>();
        builder.Services.AddTransient<DisconnectionSettingsPage>();

        // 4. Modals and Custom Components (Transient)
        builder.Services.AddTransient<PaymentConfirmationModal>();
        builder.Services.AddTransient<OtpModal>();
        builder.Services.AddTransient<VerifyingModal>();
        builder.Services.AddTransient<FlyoutMenuComponent>();

#if DEBUG
        builder.Logging.AddDebug();
#endif

        return builder.Build();
    }
}