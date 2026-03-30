using System.ComponentModel.DataAnnotations;

namespace WebAPI_AEC.Models
{
    public class Category
    {
        public int Id { get; set; }
        [MaxLength(50)]
        public string Name { get; set; }
        [MaxLength(255)]
        public string Description { get; set; }

        
        
    }
}
