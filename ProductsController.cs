// ============================================================
//  ProductsController.cs  —  Controllers/ProductsController.cs
//
//  REST API Endpoints:
//  GET    /api/products       → get all products
//  GET    /api/products/{id}  → get one product
//  POST   /api/products       → add new product
//  PUT    /api/products/{id}  → update product
//  DELETE /api/products/{id}  → delete product
// ============================================================

using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using InventoryManager.Data;
using InventoryManager.Models;

namespace InventoryManager.Controllers
{
    [ApiController]
    [Route("api/[controller]")]          // → /api/products
    public class ProductsController : ControllerBase
    {
        private readonly AppDbContext _context;

        public ProductsController(AppDbContext context)
        {
            _context = context;
        }

        // ----------------------------------------------------------
        // GET /api/products
        // Returns all products, newest first
        // ----------------------------------------------------------
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Product>>> GetAll()
        {
            var products = await _context.Products
                                         .OrderByDescending(p => p.CreatedAt)
                                         .ToListAsync();
            return Ok(products);
        }

        // ----------------------------------------------------------
        // GET /api/products/5
        // Returns one product by ID
        // ----------------------------------------------------------
        [HttpGet("{id}")]
        public async Task<ActionResult<Product>> GetById(int id)
        {
            var product = await _context.Products.FindAsync(id);

            if (product == null)
                return NotFound(new { message = $"No product found with ID = {id}" });

            return Ok(product);
        }

        // ----------------------------------------------------------
        // POST /api/products
        // Creates a new product
        // Body (JSON): { "name":"...", "category":"...", "price":0, "stockQuantity":0 }
        // ----------------------------------------------------------
        [HttpPost]
        public async Task<ActionResult<Product>> Create([FromBody] Product product)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            product.CreatedAt = DateTime.Now;

            _context.Products.Add(product);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetById), new { id = product.Id }, product);
        }

        // ----------------------------------------------------------
        // PUT /api/products/5
        // Updates an existing product
        // ----------------------------------------------------------
        [HttpPut("{id}")]
        public async Task<ActionResult<Product>> Update(int id, [FromBody] Product updated)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var product = await _context.Products.FindAsync(id);

            if (product == null)
                return NotFound(new { message = $"No product found with ID = {id}" });

            product.Name          = updated.Name;
            product.Category      = updated.Category;
            product.Price         = updated.Price;
            product.StockQuantity = updated.StockQuantity;
            product.Description   = updated.Description;

            await _context.SaveChangesAsync();

            return Ok(product);
        }

        // ----------------------------------------------------------
        // DELETE /api/products/5
        // Deletes a product
        // ----------------------------------------------------------
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var product = await _context.Products.FindAsync(id);

            if (product == null)
                return NotFound(new { message = $"No product found with ID = {id}" });

            _context.Products.Remove(product);
            await _context.SaveChangesAsync();

            return Ok(new { message = $"'{product.Name}' deleted successfully." });
        }
    }
}
