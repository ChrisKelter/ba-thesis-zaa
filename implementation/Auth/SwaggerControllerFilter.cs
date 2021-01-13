using System;
using System.Linq;
using Microsoft.AspNetCore.Mvc.Controllers;
using Microsoft.OpenApi.Models;
using Swashbuckle.AspNetCore.SwaggerGen;

namespace Auth
{
    public class SwaggerControllerFilter : IDocumentFilter
    {
        public void Apply(OpenApiDocument swaggerDoc, DocumentFilterContext context)
        {
            Console.WriteLine("Applying Filter!");

            var apiDocs = swaggerDoc.Paths.Select(pair => pair.Key).Where(key => !key.StartsWith("/auth/"));
            foreach (var path in apiDocs)
            {
                swaggerDoc.Paths.Remove(path);
            }

            var apiSchemas = context.SchemaRepository.Schemas.Select(pair => pair.Key)
                .Where(key => !key.StartsWith("Auth."));
            foreach (var schema in apiSchemas)
            {
                context.SchemaRepository.Schemas.Remove(schema);
            }

        }
    }
}