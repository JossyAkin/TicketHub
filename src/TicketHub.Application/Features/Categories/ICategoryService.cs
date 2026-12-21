using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using TicketHub.Application.Common.Models;

namespace TicketHub.Application.Features.Categories
{
    public interface ICategoryService
    {
        Task<ApiResponse<List<CategoryDto>>>GetAllAsync();
        Task<ApiResponse<CategoryDto>> GetByIdAsync(Guid id);
        Task<ApiResponse<CategoryDto>> CreateAsync(CreateCategoryDto createCategoryDto);
        Task<ApiResponse<CategoryDto>> UpdateAsync(Guid id, UpdateCategoryDto updateCategoryDto);
        Task<ApiResponse<bool>> DeleteAsync(Guid id);

    }
}