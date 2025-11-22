using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace RepositoryPattern1.Models
{
    public class Product
    {
        public int Id { get; set; }
        [StringLength(1000)]
        public string Name { get; set; }
        public decimal Price { get; set; }
        [Column(TypeName ="datetime")]
        public DateTime CreatedDate { get; set; }
        [ForeignKey("Category")]
        public int CategoryId { get; set; }
        public Category? Category { get; set; }
    }
}
