using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ApiExplorer;

using TicketHub.Application.Common.Models;
using TicketHub.Application.Features.Categories;
using TicketHub.Domain.Constants;
using TicketHub.Domain.Entities;

namespace TicketHub.Api.Controllers
{
    [Route("api/categories")]
    public class CategoriesController : BaseController
    {
        private readonly ICategoryService _categoryService;

        public CategoriesController(ICategoryService categoryService)
        {
            _categoryService = categoryService;
        }

        [HttpGet]
        [ProducesResponseType(typeof(ApiResponse<List<CategoryDto>>), StatusCodes.Status200OK)]
        public async Task<ActionResult<ApiResponse<List<CategoryDto>>>> GetAll()
        {
            return Result(await _categoryService.GetAllAsync());
        }

        [HttpGet("{id:guid}")]
        [ProducesResponseType(typeof(ApiResponse<CategoryDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<CategoryDto>), StatusCodes.Status404NotFound)]

        public async Task<ActionResult<ApiResponse<CategoryDto>>> GetById(Guid id)
        {
            return Result(await _categoryService.GetByIdAsync(id));
        }

        [HttpPost]
        [Authorize(Roles = Roles.Organizer)]
        [ProducesResponseType(typeof(ApiResponse<CategoryDto>), StatusCodes.Status201Created)]
        [ProducesResponseType(typeof(ApiResponse<CategoryDto>), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ApiResponse<CategoryDto>), StatusCodes.Status409Conflict)]

        public async Task<ActionResult<ApiResponse<CategoryDto>>> Create(CreateCategoryDto dto)
        {
            return Result(await _categoryService.CreateAsync(dto));
        }

        [HttpPut("{id:guid}")]
        [Authorize(Roles = Roles.Organizer)]
        [ProducesResponseType(typeof(ApiResponse<CategoryDto>), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ApiResponse<CategoryDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<CategoryDto>), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ApiResponse<CategoryDto>), StatusCodes.Status409Conflict)]

        public async Task<ActionResult<ApiResponse<CategoryDto>> >Update(Guid id, UpdateCategoryDto updateCategoryDto)
        {
            return Result(await _categoryService.UpdateAsync(id, updateCategoryDto));
        }

        [HttpDelete("{id:guid}")]
        [Authorize(Roles = Roles.Organizer)]

        [ProducesResponseType(typeof(ApiResponse<bool>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<bool>), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ApiResponse<bool>), StatusCodes.Status409Conflict)]

        public async Task<ActionResult<ApiResponse<bool>>> Delete(Guid id)
        {
            return Result(await _categoryService.DeleteAsync(id));
        }


    }
}