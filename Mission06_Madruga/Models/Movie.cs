using System.ComponentModel.DataAnnotations;

namespace Mission06_Madruga.Models;

public class Movie
{
    public int MovieId { get; set; }

    [Required]
    [Display(Name = "Category")]
    public int CategoryId { get; set; }

    public Category? Category { get; set; }

    [Required]
    [StringLength(200)]
    public string Title { get; set; } = string.Empty;

    [Required]
    [Range(1888, 2100)]
    public int Year { get; set; }

    [Required]
    [StringLength(100)]
    public string Director { get; set; } = string.Empty;

    [Required]
    public Rating Rating { get; set; }

    // Optional (not required in assignment)
    public bool? Edited { get; set; }

    // Optional
    [Display(Name = "Lent To")]
    [StringLength(100)]
    public string? LentTo { get; set; }

    // Optional, max 25 chars
    [StringLength(25)]
    public string? Notes { get; set; }
}
