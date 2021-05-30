using System;
using System.DirectoryServices.AccountManagement;

namespace Management.Data
{
    /// <summary>
    /// The <c>DirectoryFilters</c> class.
    /// The custom filters to query the active regarding the create date and update date
    /// </summary>
    public class DirectoryFilters : AdvancedFilters
    {
        private static string CREATED_ATTRIBUTE = "whenCreated";
        private static string UPDATED_ATTRIBUTE = "whenChanged";
        
        public DirectoryFilters(Principal p) : base(p) {}
        
        public void CreatedAfter(DateTime value)
        {
            var strValue = value.ToString("yyyyMMddHHmmss.0Z");
            AdvancedFilterSet(CREATED_ATTRIBUTE, strValue, typeof(string), MatchType.GreaterThanOrEquals);
        }

        public void UpdatedAfter(DateTime value)
        {
            var strValue = value.ToString("yyyyMMddHHmmss.0Z");
            AdvancedFilterSet(UPDATED_ATTRIBUTE, strValue, typeof(string), MatchType.GreaterThanOrEquals);
            AdvancedFilterSet(CREATED_ATTRIBUTE, strValue, typeof(string), MatchType.LessThanOrEquals); // to get just users that has been created
        }
    }
}