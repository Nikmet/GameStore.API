using System.ComponentModel.DataAnnotations;

namespace GameStore.API.DTOs;

public record CreateGameDTO(
    [Required][StringLength(50)] string Name,
    [Required][Range(1, int.MaxValue)] int GenreId,
    [Required][Range(0, double.MaxValue)] decimal Price,
    [Required] DateOnly ReleaseDate
);
