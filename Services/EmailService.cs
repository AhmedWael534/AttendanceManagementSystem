using System;
using System.Net;
using System.Net.Mail;

namespace AttendanceManagementSystem.Services;

public class EmailService
{
    public bool SendEmail(string toEmail, string subject, string body)
    {
        try
        {
            var smtpClient = new SmtpClient("smtp.gmail.com")
            {
                Port = 587,
                // Email and password for the system's email account
                Credentials = new NetworkCredential("finovate.system.noreply@gmail.com", "cpyqmfmuqkiqimyx"),
                EnableSsl = true,
            };

            var mailMessage = new MailMessage
            {
                From = new MailAddress("finovate.system.noreply@gmail.com", "Finovate Attendance System"),
                Subject = subject,
                Body = body,
                IsBodyHtml = true,
            };

            mailMessage.To.Add(toEmail);

            smtpClient.Send(mailMessage);
            return true;
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error sending email: {ex.Message}");
            return false;
        }
    }
}