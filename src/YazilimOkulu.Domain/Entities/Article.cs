using YazilimOkulu.Domain.Common;

namespace YazilimOkulu.Domain.Entities;

public class Article : BaseEntity
{
    public string Title { get; set; } = string.Empty;
    public string Content { get; set; } = string.Empty; // Markdown veya HTML içerik
    
    // Makale serisi yönetimi için sıra bilgisi
    public int OrderInSeries { get; set; }
    
    public Guid CategoryId { get; set; }
    public Category Category { get; set; } = null!;
}
