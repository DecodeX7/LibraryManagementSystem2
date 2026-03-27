using System.Net;
using System.Net.Mail;

public class EmailService
{
    public void SendEmail(string toEmail, string subject, string body)
    {
        var fromEmail = "alluthelallu@gmail.com";
        var password = "tsfwthiuafdryjln "; // Gmail App Password

        var smtp = new SmtpClient("smtp.gmail.com", 587)
        {
            Credentials = new NetworkCredential(fromEmail, password),
            EnableSsl = true
        };

        var mail = new MailMessage(fromEmail, toEmail, subject, body);

        smtp.Send(mail);
    }
}