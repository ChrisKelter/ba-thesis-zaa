using System;
using System.Linq;
using Microsoft.OpenApi.Models;
using Swashbuckle.AspNetCore.SwaggerGen;

namespace Auth
{
    /**
     * This is needed, because otherwise all the Endpoints and Schemas of the Management project would also be in the swagger view 
     */
    public class SwaggerControllerFilter : IDocumentFilter
    {
        public void Apply(OpenApiDocument swaggerDoc, DocumentFilterContext context)
        {
            var apiDocs = swaggerDoc.Paths.Select(pair => pair.Key).Where(key => key.StartsWith("/api/"));
            foreach (var path in apiDocs)
            {
                swaggerDoc.Paths.Remove(path);
            }

            var apiSchemas = context.SchemaRepository.Schemas.Select(pair => pair.Key)
                .Where(key => key.StartsWith("Management."));
            foreach (var schema in apiSchemas)
            {
                context.SchemaRepository.Schemas.Remove(schema);
            }
        }
    }
}