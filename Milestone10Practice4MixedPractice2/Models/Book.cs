namespace Milestone10Practice4MixedPractice2.Models;

public class Book
{
    public int Id { get; set; } // PK, automatically assigned
    public string Name { get; set; } = ""; // non-nullable 
    public string Author { get; set; } = "";
    public decimal Price { get; set; } // non-nullable by default, default is 0
    public bool IsAvailable { get; set; } // default is false
}