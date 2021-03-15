using System;

namespace Management
{
    public class SwaggerAppInfo
    {
        public const string Key = "ProjectDetails";
        public string Title { get; set; } = string.Empty;
        public string Version { get; set; } = string.Empty;

        public string? Description { get; set; }
        public string? Authors { get; set; }
        public string? Email { get; set; }
        public Uri? Url { get; set; }
    }
}