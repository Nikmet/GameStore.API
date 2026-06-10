namespace GameStore.API.DTOs
{
    public record GameSummaryDTO(
        int Id,
        string Name,
        string Genre,
        decimal Price,
        DateOnly ReleaseDate
    );
}
