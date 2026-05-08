using MailKit.Net.Smtp;
using MailKit.Security;
using MimeKit;

namespace Carwasa.Services
{
    public class EmailService
    {
        private const string SenderEmail = "lorainecalvo123@gmail.com";
        private const string SenderPassword = "fsxt qarv eyes sooq";
        private const string SenderName = "Carwasa";

        // ── Existing: Password Reset ─────────────────────────────────────
        public async Task<bool> SendVerificationCodeAsync(string toEmail, string code)
        {
            try
            {
                var message = new MimeMessage();
                message.From.Add(new MailboxAddress(SenderName, SenderEmail));
                message.To.Add(new MailboxAddress("", toEmail));
                message.Subject = "Carwasa - Password Reset Code";
                message.Body = new TextPart("html")
                {
                    Text = $@"
                        <div style='font-family: Arial, sans-serif; max-width: 400px; margin: auto;'>
                            <h2 style='color: #129CFF;'>Carwasa Password Reset</h2>
                            <p>Your verification code is:</p>
                            <h1 style='letter-spacing: 8px; color: #129CFF;'>{code}</h1>
                            <p>This code expires in <strong>10 minutes</strong>.</p>
                            <p>If you did not request this, ignore this email.</p>
                        </div>"
                };

                using var smtp = new SmtpClient();
                await smtp.ConnectAsync("smtp.gmail.com", 587, SecureSocketOptions.StartTls);
                await smtp.AuthenticateAsync(SenderEmail, SenderPassword);
                await smtp.SendAsync(message);
                await smtp.DisconnectAsync(true);
                return true;
            }
            catch
            {
                return false;
            }
        }

        // ── New: Payment OTP ─────────────────────────────────────────────
        public async Task<bool> SendPaymentOtpAsync(string toEmail, string otp)
        {
            try
            {
                var message = new MimeMessage();
                message.From.Add(new MailboxAddress(SenderName, SenderEmail));
                message.To.Add(new MailboxAddress("", toEmail));
                message.Subject = "Carwasa - Payment Verification Code";
                message.Body = new TextPart("html")
                {
                    Text = $@"
                        <div style='font-family: Arial, sans-serif; max-width: 400px; margin: auto;'>
                            <h2 style='color: #00AEEF;'>Carwasa Payment Verification</h2>
                            <p>You requested to pay your water bill.</p>
                            <p>Your one-time verification code is:</p>
                            <h1 style='letter-spacing: 14px; color: #003366; font-size: 40px;'>{otp}</h1>
                            <p>This code expires in <strong>10 minutes</strong>.</p>
                            <p style='color: #888; font-size: 12px;'>
                                Do not share this code with anyone.<br/>
                                If you did not request this, please ignore this email.
                            </p>
                        </div>"
                };

                using var smtp = new SmtpClient();
                await smtp.ConnectAsync("smtp.gmail.com", 587, SecureSocketOptions.StartTls);
                await smtp.AuthenticateAsync(SenderEmail, SenderPassword);
                await smtp.SendAsync(message);
                await smtp.DisconnectAsync(true);
                return true;
            }
            catch
            {
                return false;
            }
        }
    }
}