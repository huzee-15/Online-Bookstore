using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace OnlineBookStore.Models.Entities
{
    [Table("Genre")]
    public class Genre
    {
        [Key]
        [Column("genre_id")]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int GenreId { get; set; }

        [Column("name")]
        [Required]
        [Display(Name = "Genre Name")]
        public string Name { get; set; }

        public ICollection<Book>? Books { get; set; }
    }
}
