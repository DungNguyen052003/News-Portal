using System.Threading.Tasks;

namespace PRN232_News_Project.Interfaces
{
    public interface IEmailService
    {
        Task SendEmailAsync(string to, string subject, string body, bool isHtml = true);
    }
} 