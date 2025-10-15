// MyPoc.API/Program.cs
using Microsoft.AspNetCore.OData;
using Microsoft.EntityFrameworkCore;
using Microsoft.OData.ModelBuilder;
using OdataTest.API.Endpoints; // Don't forget to add this using statement
using OdataTest.Data;
using OdataTest.Data.Entities;

var builder = WebApplication.CreateBuilder(args);

// --- OData Configuration ---
// 1. Create an EDM model
var modelBuilder = new ODataConventionModelBuilder();
modelBuilder.EntitySet<Product>("Products"); // Expose the "Product" entity as "Products"

// 2. Add OData services
builder.Services.AddControllers().AddOData(
    options => options.Select().Filter().OrderBy().Expand().Count().SetMaxTop(100)
                      .AddRouteComponents("odata", modelBuilder.GetEdmModel()));
// -------------------------

// Configure the database context to use SQLite
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection") ?? "Data Source=poc.db";
builder.Services.AddDbContext<AppDbContext>(options => options.UseSqlite(connectionString));

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

//// Use controllers for OData to handle routing
//app.UseRouting();
//app.UseEndpoints(endpoints =>
//{
//    endpoints.MapControllers();
//});


// --- Register your endpoints here ---
app.MapProductRoutes();
app.MapProductODataRoutes();
// ------------------------------------

app.Run();