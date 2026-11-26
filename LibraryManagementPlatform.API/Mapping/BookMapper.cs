using LibraryManagementPlatform.API.DTOs.Requests;
using LibraryManagementPlatform.API.DTOs.Responses;
using LibraryManagementPlatform.API.Models;
using Riok.Mapperly.Abstractions;

namespace LibraryManagementPlatform.API.Mapping;

[Mapper(RequiredMappingStrategy = RequiredMappingStrategy.Target)]
public partial class BookMapper
{
    public partial BookResponse ToResponse(Book source);

    [MapperIgnoreTarget(nameof(Book.Id))]
    [MapperIgnoreTarget(nameof(Book.AvailableCopies))]
    [MapperIgnoreTarget(nameof(Book.Category))]
    [MapperIgnoreTarget(nameof(Book.Authors))]
    public partial Book ToEntity(CreateBookRequest source);

    [MapperIgnoreTarget(nameof(Book.Id))]
    [MapperIgnoreTarget(nameof(Book.AvailableCopies))]
    [MapperIgnoreTarget(nameof(Book.Category))]
    [MapperIgnoreTarget(nameof(Book.Authors))]
    public partial void UpdateEntity(UpdateBookRequest source, Book target);
}