using System.Net.WebSockets;
using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore.Metadata;
using SmartMarketPlaceAPI.Model.Domain;
using SmartMarketPlaceAPI.Model.DTO;
using SmartMarketPlaceAPI.Repositories;

namespace SmartMarketPlaceAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CategoriesController : ControllerBase
    {
        private readonly IMapper mapper;
        private readonly ICategoryRepository repository;

        public CategoriesController(IMapper mapper, ICategoryRepository repository)
        {
            this.mapper = mapper;
            this.repository = repository;
        }


        [HttpPost]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> CreateCategory([FromBody] AddCategoryDto addCategoryDto)
        {
            var domaincategory = mapper.Map<Category>(addCategoryDto);
            var result = await repository.CreateCategoryAsync(domaincategory);
            if(result.error != null)
            {
                return BadRequest(result.error);
            }
            var categoryDto = mapper.Map<CategoryDto>(result.category);
            return CreatedAtAction(nameof(GetCategoryById), new { id = categoryDto.Id }, categoryDto);
        }

        [HttpGet]
        [Route("{id:int}")]
        [Authorize(Roles = "Admin, User")]
        public async Task<IActionResult> GetCategoryById([FromRoute] int id)
        {
            var category = await repository.GetCategoryByIdAsync(id);
            if (category == null)
            {
                return NotFound();
            }
            var categorydto = mapper.Map<CategoryDto>(category);
            return Ok(categorydto);
        }


        [HttpGet]
        [Authorize(Roles = "Admin, User")]
        public async Task<IActionResult> GetAllCategories()
        {
            var categories = await repository.GetAllCategoriesAsync();

             return Ok(mapper.Map<List<CategoryDto>>(categories));
        }

        [HttpDelete]
        [Authorize(Roles = "Admin")]
        [Route("{id:int}")]
        public async Task<IActionResult> DeleteCategory([FromRoute]int id)
        {
            var isDeleted = await repository.DeleteCategoryById(id);
            if (isDeleted == null)
            {
                return NotFound($"System is unable to find and delete the category with Id:{id}");
            }
           else if(isDeleted == false)
            {
                return BadRequest($"System is unable to delete the category with Id:{id} because it has products associated with it.");
            }
            return Ok($"Category with Id:{id} is deleted successfully.");
            
        }

        [HttpPut]
        [Authorize(Roles = "Admin")]
        [Route("{id:int}")]
        public async Task<IActionResult> UpdateCategory([FromRoute] int id, [FromBody] UpdateCategoryDto updateCategoryDto)
        {
            var category = mapper.Map<Category>(updateCategoryDto);
            category = await repository.UpdateCategoryByIdAsync(id, category);
            if (category == null)
            {
                return NotFound($"System is unable to find and update the category with Id:{id}");
            }
            return Ok(mapper.Map<CategoryDto>(category));
        }
    }
}
