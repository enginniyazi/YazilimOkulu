using YazilimOkulu.Domain.Common;

namespace YazilimOkulu.Domain.Entities;

public class Course : BaseEntity
{
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string? ImageUrl { get; set; }
    
    // Udemy/Dış Kaynak bilgileri
    public string? UdemyUrl { get; set; }
    public bool IsUdemyCourse => !string.IsNullOrEmpty(UdemyUrl);
    
    // Canlı Eğitim bilgileri
    public bool IsLive { get; set; }
    public string? MeetingUrl { get; set; } // Zoom/Meet linki
    public DateTime? NextSessionDate { get; set; }

    public Guid CategoryId { get; set; }
    public Category Category { get; set; } = null!;
}
