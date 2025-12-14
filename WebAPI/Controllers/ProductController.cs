using Microsoft.AspNetCore.Mvc;
using WebAPI.Domain;
using WebAPI.Repositories;

namespace WebAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ProductController : ControllerBase
{
    private readonly IProductRepository _productRepository;
    private readonly WebAPI.Services.IKafkaProducer _kafkaProducer;

    public ProductController(IProductRepository productRepository, WebAPI.Services.IKafkaProducer kafkaProducer)
    {
        _productRepository = productRepository;
        _kafkaProducer = kafkaProducer;
    }

    /// <summary>
    /// Get all products
    /// </summary>
    [HttpGet]
    public async Task<ActionResult<List<Product>>> GetAll()
    {
        var products = await _productRepository.GetAllAsync();
        return Ok(products);
    }

    /// <summary>
    /// Get a product by ID
    /// </summary>
    [HttpGet("{id}")]
    public async Task<ActionResult<Product>> GetById(int id)
    {
        var product = await _productRepository.GetByIdAsync(id);
        if (product == null)
            return NotFound();
        return Ok(product);
    }

    /// <summary>
    /// Create a new product
    /// </summary>
    [HttpPost]
    public async Task<ActionResult<Product>> Create([FromBody] Product product)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        var createdProduct = await _productRepository.CreateAsync(product);
        // publish event
        await _kafkaProducer.ProduceAsync("product.created", createdProduct);
        return CreatedAtAction(nameof(GetById), new { id = createdProduct.Id }, createdProduct);
    }

    /// <summary>
    /// Update an existing product
    /// </summary>
    [HttpPut("{id}")]
    public async Task<ActionResult<Product>> Update(int id, [FromBody] Product product)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        var existingProduct = await _productRepository.GetByIdAsync(id);
        if (existingProduct == null)
            return NotFound();

        product.Id = id;
        var updatedProduct = await _productRepository.UpdateAsync(product);
        // publish event
        await _kafkaProducer.ProduceAsync("product.updated", updatedProduct);
        return Ok(updatedProduct);
    }

    /// <summary>
    /// Delete a product
    /// </summary>
    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var success = await _productRepository.DeleteAsync(id);
        if (!success)
            return NotFound();
        // publish delete event (payload contains id)
        await _kafkaProducer.ProduceAsync("product.deleted", new { Id = id });
        return NoContent();
    }
}