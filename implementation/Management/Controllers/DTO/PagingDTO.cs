using System.Collections.Generic;
using Microsoft.AspNetCore.Mvc;

namespace Management.Controllers.DTO
{
    /// <summary>
    /// The <c>PagingRequestDTO</c> class.
    /// This class represents the data transfer object for pagination requests via the REST API.
    /// </summary>
    [BindProperties]
    public class PagingRequestDTO
    {
        /// <value>pre defined max number of elements per page</value>
        private const int MaxPageSize = 100;
        /// <value>Pages number for which the elements will be requested</value>
        public int PageNumber { get; set; } = 1;
        /// <value>Attribute of which the elements should be sorted</value>
        public string? OrderBy { get; set; }
        /// <value>Sort order of the elements: asc for ascending and desc for descending</value>
        public string SortOrder { get; set; } = "asc";
        /// <value>Value after which the elements should be filtered</value>
        public string? Filter { get; set; }
        
        /// <value>Number of elements that should be returned for the requested page number</value>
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

    /// <summary>
    /// The <c>PagingResponseDTO</c> class.
    /// This class creates the data transfer object for pagination responses via the REST API.
    /// </summary>
    [BindProperties]
    public class PagingResponseDTO<T>
    {
        /// <value>Number of all available Elements</value>
        public long Count = 0;
        /// <value>List of elements of the current requested page</value>
        public List<T> Elements = new();
    }
}