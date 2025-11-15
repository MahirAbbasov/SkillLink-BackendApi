namespace Skill_Link__Final_Project_.Service.Interfaces
{
    public interface IEmailService
    {
        Task SendEmailAsync(string to, string subject, string html);
        
    }
}
