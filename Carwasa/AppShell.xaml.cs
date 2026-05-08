namespace Carwasa;

public partial class AppShell : Shell
{
    public AppShell()
    {
        InitializeComponent();

        // ── Forgot Password Flow ──────────────────────────────────
        Routing.RegisterRoute("ForgotPasswordPage", typeof(ForgotPasswordPage));
        Routing.RegisterRoute("VerifyCodePage", typeof(VerifyCodePage));
        Routing.RegisterRoute("CreateNewPasswordPage", typeof(CreateNewPasswordPage));

        // ── Payment Flow ──────────────────────────────────────────
        Routing.RegisterRoute("PaymentReciept", typeof(PaymentReciept));
    }
}