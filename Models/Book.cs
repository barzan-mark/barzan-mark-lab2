using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Barzan_Mark_Lab2.Models;

public class Book
{
    public int ID { get; set; }
    
    [Display(Name = "Book Title")]
    [Required]
    [StringLength(150, MinimumLength = 3)]
    public string Title { get; set; }
    
    public int? AuthorsID { get; set; }
    
    public Authors? Authors { get; set; }
    
    [Column(TypeName="decimal(6, 2)")]
    [Range(0.01, 500)]
    public decimal Price { get; set; }
    
    [DataType(DataType.Date)]
    public DateTime PublishingDate { get; set; }
    
    public int? PublisherID { get; set; }
    public Publisher? Publisher { get; set; }
    
    [Display(Name = "Categories")]
    public ICollection<BookCategory>? BookCategories { get; set; }
    
    public ICollection<Borrowing>? Borrowings { get; set; }
}