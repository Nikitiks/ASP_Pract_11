using System.ComponentModel.DataAnnotations;

namespace ASP_Pract_11.Models
{
    public class Product
    {
        [Key]
        public int Id { get; set; }

        [Display(Name = "Name")]
        [Required(ErrorMessage ="Enter name")]
        public string Name { get; set; }

        [Display(Name="Category")]
        [Required(ErrorMessage ="Enter category")]
        public string Category { get; set; }

        [Display(Name="Description")]
        [Required(ErrorMessage ="Enter discription")]
        [StringLength(1000,ErrorMessage = "The description exceeds the 1000 character limit.")]
        public string Description { get; set; }

        [Display(Name="Price")]
        [Required(ErrorMessage ="Enter Price")]
        [Range(1,10000,ErrorMessage ="Price is over range")]
        public decimal Price { get; set; }

        [Display(Name="TotalQuantity")]
        [Required(ErrorMessage ="Enter total quantity")]
        public int TotalQuantity { get; set; }

        [Display(Name ="Date Added")]
        [Required(ErrorMessage ="Enter date added")]
        
        public DateTime DateAdded { get; set; }
    }
}
