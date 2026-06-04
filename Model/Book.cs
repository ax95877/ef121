using System.ComponentModel.DataAnnotations;

namespace efcore.Model
{
    public class Book
    {
        [Key]
        public int Id { get; set; }
        public string Title { get; set; }
    }
}
