public class Category : BaseEntity
{
    public string Name { get; set; }
    public int? ParentId { get; set; }
    public Category Parent { get; set; }
    public ICollection<Category> SubCategories { get; set; }
    public ICollection<Ad> Ads { get; set; }
    public bool IsActive { get; set; } // Add this property to fix CS1061
}