using MailKit.Net.Smtp;
using Microsoft.Extensions.Options;
using MimeKit;
using TVCARE_BACKEND.Models;

namespace TVCARE_BACKEND.Services
{
    public class EmailService : IEmailService
    {
        private readonly EmailSettings _settings;

        public EmailService(IOptions<EmailSettings> options)
        {
            _settings = options.Value;
        }

        public async Task SendInvoiceAsync(string toEmail, Invoice invoice)
        {
            var message = new MimeMessage();
            message.From.Add(
                new MailboxAddress(
                    _settings.FromName,
                    _settings.FromEmail
                )
            );

            message.To.Add(MailboxAddress.Parse(toEmail));
            message.Subject = "Hóa đơn sửa chữa - TVCARE";

            message.Body = new TextPart("plain")
            {
                Text = $"""
    Kính chào {invoice.CustomerName},

    TVCARE trân trọng gửi đến bạn thông tin hóa đơn sửa chữa như sau:

    ----------------------------------------
    🛠  Dịch vụ       : {invoice.Service}
    💰  Tổng tiền     : {invoice.TotalAmount:N0} VNĐ
    📅  Ngày lập hóa đơn : {invoice.InvoiceDate:dd/MM/yyyy}
    ----------------------------------------

    Nếu bạn cần thêm thông tin hoặc hỗ trợ sau sửa chữa,
    đừng ngần ngại liên hệ với TVCARE nhé.

    Xin chân thành cảm ơn bạn đã tin tưởng và lựa chọn dịch vụ của chúng tôi.

    Trân trọng,
    TVCARE
    """
            };


            using var smtp = new SmtpClient();
            await smtp.ConnectAsync(
                _settings.SmtpServer,
                _settings.SmtpPort,
                false
            );

            await smtp.AuthenticateAsync(
                _settings.SmtpUsername,
                _settings.SmtpPassword
            );

            await smtp.SendAsync(message);
            await smtp.DisconnectAsync(true);
        }
    }
}
