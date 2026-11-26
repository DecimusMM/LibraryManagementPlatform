using LibraryManagementPlatform.API.DTOs.Requests;
using LibraryManagementPlatform.API.DTOs.Responses;
using LibraryManagementPlatform.API.Models;
using Riok.Mapperly.Abstractions;

namespace LibraryManagementPlatform.API.Mapping;

[Mapper(RequiredMappingStrategy = RequiredMappingStrategy.Target)]
public partial class AuthorMapper
{
    public partial DetailedAuthorResponse ToDetailedAuthorResponse(Author source);
   
    public partial AuthorResponse ToAuthorResponse(Author source);
    
    [MapperIgnoreTarget(nameof(Author.Id))]
    [MapperIgnoreTarget(nameof(Author.Books))]
    public partial Author ToEntity(CreateAuthorRequest source);

    [MapperIgnoreTarget(nameof(Author.Id))]
    [MapperIgnoreTarget(nameof(Author.Books))]
    public partial void UpdateEntity(UpdateAuthorRequest source, Author target);
}