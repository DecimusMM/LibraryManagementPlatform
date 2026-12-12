using Microsoft.AspNetCore.Mvc;

namespace LibraryManagementPlatform.API.DTOs.RequestParameters;

// WARMING: Property names define the public API contract (query parameter names)
// Do not rename properties without considering the impact on existing clients.

public class PaginationParameters
{
    private const int DefaultPageNumber = 1;
    private const int DefaultPageSize = 10;
    private const int MinPageNumber = 1;
    private const int MinPageSize = 1;
    private const int MaxPageSize = 50;
    
    private int _pageNumber = DefaultPageNumber;
    [FromQuery(Name="pageNumber")]//Sets the name of query parameter from url,
                                  //so the code change won't affect any client
    public int PageNumber
    {
        get => _pageNumber; 
        set => _pageNumber = value < MinPageNumber ? MinPageNumber : value;
    }
    
    private int _pageSize = DefaultPageSize;
    [FromQuery(Name="pageSize")]//Freezes same name of query parameters in urls
    public int PageSize
    {
        get => _pageSize; 
        set => _pageSize = value < MinPageSize || value > MaxPageSize  ? MinPageSize : value;
    }
}