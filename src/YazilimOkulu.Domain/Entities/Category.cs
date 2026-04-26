using YazilimOkulu.Domain.Common;

namespace YazilimOkulu.Domain.Entities;

public class Category : BaseEntity
{
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    
    // Navigation properties
    public ICollection<Course> Courses { get; set; } = new List<Course>();
    public ICollection<Article> Articles { get; set; } = new List<Article>();
}
