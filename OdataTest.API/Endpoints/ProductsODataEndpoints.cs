using Microsoft.AspNetCore.OData.Query;
using OdataTest.Data;
using OdataTest.Data.Entities;

namespace OdataTest.API.Endpoints
{
    public static class ProductsODataEndpoints
    {
        public static void MapProductODataRoutes(this IEndpointRouteBuilder app)
        {
            var group = app.MapGroup("/odata");

            group.MapGet("/Products", (ODataQueryOptions<Product> options, AppDbContext db) =>
            {
                // Start with your IQueryable data source
                IQueryable<Product> queryableProducts = db.Products;

                // Manually apply the OData query options
                var results = options.ApplyTo(queryableProducts);

                return Results.Ok(results);
            });
        }
    }
}
