namespace OnlineBookStore.Models.Entities
{
    public class Book
    {
        public int Id { get; set; } // Add this property to fix CS1061
        public string Title { get; set; }
        public string Author { get; set; }
        public decimal Price { get; set; }
        // Add other properties as needed
    }
}