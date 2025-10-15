using Microsoft.AspNetCore.OData.Query;
using Microsoft.EntityFrameworkCore;
using OdataTest.Data;
using OdataTest.Data.Entities;

namespace OdataTest.API.Endpoints
{
    public static class ProductEndpoints
    {
        public static void MapProductRoutes(this IEndpointRouteBuilder app)
        {
            var group = app.MapGroup("/products");

            group
                .MapGet("/", (ODataQueryOptions<Product> options, AppDbContext db) =>
                {
                    // The magic happens here: apply the OData query to your IQueryable
                    return Results.Ok(options.ApplyTo(db.Products));
                })
                .WithName("GetProducts")
                .WithOpenApi();
        }

        // Forma original de definir os endpoints
        public static void MapProductRoutesOG(this IEndpointRouteBuilder app)
        {
            var group = app.MapGroup("/products");

            group.MapGet("/", async (AppDbContext db) =>
                await db.Products.ToListAsync())
               .WithName("GetProducts")
               .WithOpenApi();

            group.MapGet("/{id}", async (int id, AppDbContext db) =>
                await db.Products.FindAsync(id)
                    is Product product
                        ? Results.Ok(product)
                        : Results.NotFound())
               .WithName("GetProductById")
               .WithOpenApi();

            group.MapPost("/", async (Product product, AppDbContext db) =>
            {
                db.Products.Add(product);
                await db.SaveChangesAsync();
                return Results.Created($"/products/{product.Id}", product);
            })
            .WithName("CreateProduct")
            .WithOpenApi();
        }
    }
}
