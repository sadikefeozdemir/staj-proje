namespace EgitimPortali.Core;

public static class EventStatusHelper
{
    public static string GetEventStatus(DateTime eventDate)
    {
        if (eventDate >= DateTime.UtcNow)
        {
            return "Yaklaşan";
        }
        else
        {
            return "Geçmiş";
        }
    }
}
