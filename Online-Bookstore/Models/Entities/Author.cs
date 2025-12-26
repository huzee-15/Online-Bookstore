using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace OnlineBookStore.Models.Entities
{
    [Table("Author")]
    public class Author
    {
        [Key]
        [Column("author_id")]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int AuthorId { get; set; }

        [Column("name")]
        [Required]
        [Display(Name = "Author Name")]
        public string Name { get; set; }

        [Column("bio")]
        public string? Bio { get; set; }

        public ICollection<Book>? Books { get; set; }
    }
}
