using System.Collections.Generic;
using Microsoft.AspNetCore.Mvc;

namespace Management.Controllers.DTO
{
    /// <summary>
    /// The <c>PagingRequestDTO</c> class.
    /// Is is the data transfer object for pagination requests via the REST API.
    /// </summary>
    [BindProperties]
    public class PagingRequestDTO
    {
        private const int MaxPageSize = 100;
        public int PageNumber { get; set; } = 1;
        public string? OrderBy { get; set; }
        public string SortOrder { get; set; } = "asc";

        public string? Filter { get; set; }
        
        public int PageSize
        {
            get => _pageSize;

            set
            {
                _pageSize = value < 1 ? 1 : value;
                _pageSize = _pageSize > MaxPageSize ? MaxPageSize : _pageSize;
            }
        }

        private int _pageSize { get; set; } = 5;
    }

    [BindProperties]
    public class PagingResponseDTO<T>
    {
        public long Count = 0;
        public List<T> Elements = new();
    }
}