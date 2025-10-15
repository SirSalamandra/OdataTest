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

    // Precisa adicionar a notation [EnableQuery] para habilitar as opções de consulta do OData
    [EnableQuery]
    // Consultas deve retornar IQueryable o OData poder aplicar os filtros corretamente
    public ActionResult<IQueryable<Product>> Get()
    {
        return Ok(_db.Products);
    }
}