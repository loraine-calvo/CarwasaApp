using Carwasa.Services;
using MailKit.Net.Smtp;
using MailKit.Security;
using MimeKit;

namespace Carwasa;

public partial class VerifyingModal : ContentPage
{
    private readonly string recipientEmail;
    private readonly bool _isPayment;

    private const string SMTP_HOST = "smtp.gmail.com";
    private const int SMTP_PORT = 587;
    private const string SENDER_EMAIL = "lorainecalvo123@gmail.com";
    private const string SENDER_PASSWORD = "fsxt qarv eyes sooq";
    private const string SENDER_NAME = "Carwasa Water Service";

    public VerifyingModal(string email, bool isPayment = false)
    {
        InitializeComponent();
        recipientEmail = email;
        _isPayment = isPayment;
        _ = ProcessAsync();
    }

    private async Task ProcessAsync()
    {
        try
        {
            if (_isPayment)
            {
                // Send confirmation email then go straight to receipt
                await SendPaymentConfirmationEmailAsync(recipientEmail);
                await Task.Delay(2000);

                await Navigation.PopModalAsync(false);

                SessionService.HasPaid = true;
                await Shell.Current.GoToAsync("///PaymentRecieptPage");
            }
            else
            {
                // Non-payment: send code → go to VerificationCodePage
                string generatedCode = new Random().Next(100000, 999999).ToString();
                bool emailSent = await SendVerificationEmailAsync(recipientEmail, generatedCode);

                await Navigation.PopModalAsync(false);

                if (emailSent)
                {
                    await Navigation.PushModalAsync(
                        new VerificationCodePage(generatedCode, recipientEmail, false), false);
                }
                else
                {
                    await Application.Current!.MainPage!.DisplayAlert("Error",
                        "Failed to send verification code. Please check your connection.", "OK");
                }
            }
        }
        catch (Exception ex)
        {
            await Navigation.PopModalAsync(false);
            await Application.Current!.MainPage!.DisplayAlert("Error",
                $"An error occurred: {ex.Message}", "OK");
        }
    }

    private async Task SendPaymentConfirmationEmailAsync(string toEmail)
    {
        try
        {
            var message = new MimeMessage();
            message.From.Add(new MailboxAddress(SENDER_NAME, SENDER_EMAIL));
            message.To.Add(new MailboxAddress("", toEmail));
            message.Subject = "Carwasa - Payment Confirmed";

            var bodyBuilder = new BodyBuilder
            {
                HtmlBody = $@"
                <html>
                <body style='font-family: Arial, sans-serif; padding: 20px; background-color: #f5f5f5;'>
                    <div style='max-width: 600px; margin: 0 auto; background-color: white;
                                padding: 30px; border-radius: 10px;'>
                        <h1 style='color: #00AEEF;'>Carwasa Water Service</h1>
                        <h2 style='color: #333;'>Payment Confirmed ✅</h2>
                        <p style='color: #666; font-size: 16px;'>
                            Your water bill payment has been successfully processed.
                        </p>
                        <p style='color: #666; font-size: 14px;'>
                            Thank you for using Carwasa Water Service.
                        </p>
                        <hr style='border: none; border-top: 1px solid #e0e0e0; margin: 30px 0;'/>
                        <p style='color: #999; font-size: 12px; text-align: center;'>
                            © 2026 Carwasa Water Service. All rights reserved.
                        </p>
                    </div>
                </body>
                </html>"
            };

            message.Body = bodyBuilder.ToMessageBody();

            using var client = new SmtpClient();
            await client.ConnectAsync(SMTP_HOST, SMTP_PORT, SecureSocketOptions.StartTls);
            await client.AuthenticateAsync(SENDER_EMAIL, SENDER_PASSWORD);
            await client.SendAsync(message);
            await client.DisconnectAsync(true);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Email error: {ex.Message}");
        }
    }

    private async Task<bool> SendVerificationEmailAsync(string toEmail, string code)
    {
        try
        {
            var message = new MimeMessage();
            message.From.Add(new MailboxAddress(SENDER_NAME, SENDER_EMAIL));
            message.To.Add(new MailboxAddress("", toEmail));
            message.Subject = "Your Carwasa Verification Code";

            var bodyBuilder = new BodyBuilder
            {
                HtmlBody = $@"
                <html>
                <body style='font-family: Arial, sans-serif; padding: 20px; background-color: #f5f5f5;'>
                    <div style='max-width: 600px; margin: 0 auto; background-color: white;
                                padding: 30px; border-radius: 10px;'>
                        <h1 style='color: #00AEEF;'>Carwasa Water Service</h1>
                        <h2 style='color: #333;'>Verification Code</h2>
                        <p style='color: #666; font-size: 16px;'>Your verification code is:</p>
                        <div style='background-color: #f0f8ff; border: 2px solid #00AEEF;
                                    border-radius: 8px; padding: 20px; margin: 20px 0;
                                    text-align: center;'>
                            <span style='font-size: 32px; font-weight: bold;
                                         color: #00AEEF; letter-spacing: 8px;'>{code}</span>
                        </div>
                        <p style='color: #666; font-size: 14px;'>
                            This code expires in 10 minutes. Do not share it with anyone.
                        </p>
                        <hr style='border: none; border-top: 1px solid #e0e0e0; margin: 30px 0;'/>
                        <p style='color: #999; font-size: 12px; text-align: center;'>
                            © 2026 Carwasa Water Service. All rights reserved.
                        </p>
                    </div>
                </body>
                </html>"
            };

            message.Body = bodyBuilder.ToMessageBody();

            using var client = new SmtpClient();
            await client.ConnectAsync(SMTP_HOST, SMTP_PORT, SecureSocketOptions.StartTls);
            await client.AuthenticateAsync(SENDER_EMAIL, SENDER_PASSWORD);
            await client.SendAsync(message);
            await client.DisconnectAsync(true);

            return true;
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Email error: {ex.Message}");
            return false;
        }
    }
}