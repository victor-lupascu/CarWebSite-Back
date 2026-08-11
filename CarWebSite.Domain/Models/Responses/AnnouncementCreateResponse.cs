using CarWebSite.Domain.Models.Announcement;

namespace CarWebSite.Domain.Models.Responses
{
    public class AnnouncementCreateResponse : ActionResponse
    {
        public AnnouncementResponseDto? Announcement { get; set; }
    }
}
