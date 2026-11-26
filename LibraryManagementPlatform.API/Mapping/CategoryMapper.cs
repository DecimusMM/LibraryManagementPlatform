using LibraryManagementPlatform.API.DTOs.Requests;
using LibraryManagementPlatform.API.DTOs.Responses;
using LibraryManagementPlatform.API.Models;
using Riok.Mapperly.Abstractions;

namespace LibraryManagementPlatform.API.Mapping;

[Mapper]
public partial class CategoryMapper
{
    public partial CategoryResponse ToCategoryAuthor(Category source);
    
    [MapperIgnoreTarget(nameof(Category.Id))]
    public partial Category ToEntity(CreateCategoryRequest source);

    [MapperIgnoreTarget(nameof(Category.Id))]
    public partial void UpdateEntity(UpdateCategoryRequest source, Category target);
}