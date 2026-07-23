using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SmartMarketPlaceAPI.Model.Domain;
using SmartMarketPlaceAPI.Model.DTO;
using SmartMarketPlaceAPI.Repositories;

namespace SmartMarketPlaceAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductsController : ControllerBase
    {
        private readonly IProductsRepository repository;
        private readonly IMapper mapper;

        public ProductsController(IProductsRepository repository, IMapper mapper)
        {
            this.repository = repository;
            this.mapper = mapper;
        }

        [HttpPost]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> CreateProduct([FromBody] AddProductDto productDto)
        {
            if(productDto.Quantity <= 0)
            {
                return BadRequest("Quantity cannot be negative");
            }
            if(productDto.Price <= 0)
            {
                return BadRequest("Price cannot be negative");
            }
            if(string.IsNullOrWhiteSpace(productDto.ProductName))
            {
                return BadRequest("Product name cannot be empty");
            }
            if(productDto.CategoryId <= 0)
            {
                return BadRequest("CategoryId cannot be negative or 0");
            }

            var product = mapper.Map<Product>(productDto);
             var result = await repository.CreateProductAsync(product);
            if (result.product == null)
            {
                return BadRequest(result.error);
            }
            return CreatedAtAction(nameof(GetProductById),new { id = result.product.ProductId },
                    mapper.Map<ProductDto>(result.product));
        }

        [HttpGet]
        [Authorize(Roles = "Admin,User")]
        [Route("{id:guid}")]
        public async Task<IActionResult> GetProductById([FromRoute] Guid id)
        {
            var product = await repository.GetProductByIdAsync(id);
            if (product == null)
            {
                return NotFound("There is no such an option");
            }
            return Ok(mapper.Map<ProductDto>(product));
        }

        [HttpPut]
        [Route("{id:guid}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Update([FromBody] UpdateProductDto updateProductDto, [FromRoute] Guid id)
        {
            var product = mapper.Map<Product>(updateProductDto);
            product = await repository.UpdateProductAsync(product, id);
            if (product == null)
            {
                return NotFound("There is no such product . Not possible to update the product");
            }
            return Ok(mapper.Map<ProductDto>(product));
        }

        [HttpDelete]
        [Route("{id:guid}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete([FromRoute] Guid id)
        {
            var product = await repository.DeleteProductAsync(id);
            if (product == null)
            {
                return NotFound();
            }
            return Ok(mapper.Map<ProductDto>(product));
        }
        
        [HttpGet]
        [Authorize(Roles = "Admin,User")]
        public async Task<IActionResult> GetAllProducts([FromQuery] string? filterOn, [FromQuery] string? filterQuery, [FromQuery] string? sortBy, [FromQuery] bool? isAscending, [FromQuery] int pageNumber = 1, [FromQuery] int pageSize = 100)
        {
            var products = await repository.GetAllProductsAsync(filterOn, filterQuery, sortBy, isAscending ?? true, pageNumber, pageSize);
            var productsdto= mapper.Map<List<ProductDto>>(products);
            return Ok(productsdto);
        }
    }
}
