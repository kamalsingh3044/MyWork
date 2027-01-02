using System.ComponentModel.DataAnnotations;

namespace DotnetApi.Dtos;

/// <summary>
/// Payload for creating a new product.
/// </summary>
public sealed record CreateProductRequest
{
    [Required]
    [StringLength(100, MinimumLength = 2)]
    public string Name { get; init; } = string.Empty;

    [Required]
    [StringLength(50, MinimumLength = 2)]
    public string Category { get; init; } = string.Empty;

    [Range(0.01, 1_000_000)]
    public decimal Price { get; init; }

    [Range(0, 100_000)]
    public int Stock { get; init; }
}

/// <summary>
/// Payload for updating an existing product.
/// </summary>
public sealed record UpdateProductRequest
{
    [Required]
    [StringLength(100, MinimumLength = 2)]
    public string Name { get; init; } = string.Empty;

    [Required]
    [StringLength(50, MinimumLength = 2)]
    public string Category { get; init; } = string.Empty;

    [Range(0.01, 1_000_000)]
    public decimal Price { get; init; }

    [Range(0, 100_000)]
    public int Stock { get; init; }
}
