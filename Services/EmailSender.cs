namespace DemoMVC.Services;

public class EmailSender : IEmailSender
{
    public Task SendEmailAsync(string email, string subject, string htmlMessage)
    {
        Console.WriteLine("\n================== [EMAIL CONSOLE LOG] ==================");
        Console.WriteLine($"Gửi tới: {email}");
        Console.WriteLine($"Tiêu đề: {subject}");
        Console.WriteLine($"Nội dung / Link: {htmlMessage}");
        Console.WriteLine("=========================================================\n");

        return Task.CompletedTask;
    }
}