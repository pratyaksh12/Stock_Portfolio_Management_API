using System;
using System.ComponentModel.DataAnnotations;

namespace api.Dtos.Stock;

public class CreteStockRequestDto
{
    [Required]
    [MaxLength(10, ErrorMessage ="Title cannot be over 10 characters")]
    public string Symbol { get; set; } = string.Empty;
    [Required]
    [MaxLength(50, ErrorMessage ="Company name cannot be over 50 characters")]
    public string CompanyName { get; set; } = string.Empty;
    [Required]
    [Range(1, 1000000)]
    public decimal Purchase { get; set; }
    [Required]
    [Range(0, 100)]
    public decimal LastDiv{get; set;}
    [Required]
    [MinLength(5, ErrorMessage ="Industry name must be atleast 5 characters")]
    [MaxLength(50, ErrorMessage ="Industry cannot cannot be over 280 characters")]
    public string? Industry { get; set; } = string.Empty;
    [Required]
    [Range(0, 10000000000000000)]
    public long MarketCap {get; set;}
}
