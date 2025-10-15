using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.OData.Query;
using Microsoft.AspNetCore.OData.Routing.Controllers;
using OdataTest.Data;
using OdataTest.Data.Entities;

namespace MyPoc.API.Controllers;

public class ProductsController : ODataController
{
    private readonly AppDbContext _db;

    public ProductsController(AppDbContext db)
    {
        _db = db;
    }

    [EnableQuery]
    public ActionResult<IQueryable<Product>> Get()
    {
        return Ok(_db.Products);
    }
}