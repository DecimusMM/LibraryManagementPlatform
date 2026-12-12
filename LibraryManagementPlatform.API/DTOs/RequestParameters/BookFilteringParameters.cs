using Microsoft.AspNetCore.Mvc;

namespace LibraryManagementPlatform.API.DTOs.RequestParameters;

public record BookFilteringParameters(
    [property: FromQuery(Name = "title")] string? Title,
    [property: FromQuery(Name = "categoryId")] Guid? CategoryId,
    [property: FromQuery(Name = "authorId")] Guid? AuthorId
);