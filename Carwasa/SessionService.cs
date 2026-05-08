using Carwasa.Models;

namespace Carwasa.Services // Changed from CarwasaApp to match your project structure
{
    public static class SessionService
    {
        public static bool HasPaid { get; set; } = false;
        public static User? CurrentUser { get; set; }
    }
}