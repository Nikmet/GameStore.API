using System.ComponentModel.DataAnnotations;

namespace GameStore.API.DTOs;

public record UpdateGameDTO(
    [Required][StringLength(50)] string Name,
    [StringLength(50)] string Genre, 
    [Required][Range(0, double.MaxValue)] decimal Price,
    [Required] DateOnly ReleaseDate
);
