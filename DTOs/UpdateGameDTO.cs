using System.ComponentModel.DataAnnotations;

namespace GameStore.API.DTOs;

public record UpdateGameDTO(
    [Required][StringLength(50)] string Name,
    [Required] int GenreId, 
    [Required][Range(0, double.MaxValue)] decimal Price,
    [Required] DateOnly ReleaseDate
);
