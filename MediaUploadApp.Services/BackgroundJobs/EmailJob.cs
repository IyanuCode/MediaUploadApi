
namespace MediaUploadApp.Services.BackgroundJobs
{
    public class EmailJob
    {
        public Task SendWelcomeEmail(string email)
        {
            Console.WriteLine($" Email sent to {email}");
            return Task.CompletedTask;
        }
    }
}