using System;
using Management.Data.Model;

namespace Management.Controllers.DTO
{
    public class PagingDTO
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
}