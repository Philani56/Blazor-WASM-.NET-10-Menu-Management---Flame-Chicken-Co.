using System.ComponentModel.DataAnnotations;

namespace BlazorWASM.Models
{
    public class Menu
    {
      [Key]
      public int Id { get; set; }
      public string Name { get; set; }
      public string Description { get; set; }
      public float Price { get; set; }
      public string Category { get; set; }
     }
}

