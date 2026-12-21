using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AutoMapper;
using TicketHub.Application.Common.Models;
using TicketHub.Domain.Entities;
using TicketHub.Application.Common.Interfaces;

using Microsoft.EntityFrameworkCore;
using AutoMapper.QueryableExtensions;


namespace TicketHub.Application.Features.Categories
{
    public class CategoryService : ICategoryService
    {
        private readonly IApplicationDbContext _context;
        private readonly IMapper _mapper;

        public CategoryService(IApplicationDbContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        public async Task<ApiResponse<CategoryDto>> GetByIdAsync(Guid id)
        {
           var category = await _context.Categories
           .AsNoTracking()
           .FirstOrDefaultAsync(c => c.Id == id);

           if(category is null)
            
             return ApiResponse<CategoryDto>.NotFound($"Category with id {id} not found");
            
            return ApiResponse<CategoryDto>.Ok(_mapper.Map<CategoryDto>(category), "Category retrived Succesfully.");

        }

        public async Task<ApiResponse<CategoryDto>> CreateAsync(CreateCategoryDto dto)
        {
            var nameTaken = await _context.Categories.
            AnyAsync(c =>c.Name == dto.Name);

            if(nameTaken)
              return ApiResponse<CategoryDto>.Conflict($"A category named '{dto.Name}' already exists.");

            var category = _mapper.Map<Category>(dto);

            _context.Categories.Add(category);
            await _context.SaveChangesAsync();

            return ApiResponse<CategoryDto>.Created(_mapper.Map<CategoryDto>(category), "Category created succesfully.");
        }

        public async Task<ApiResponse<List<CategoryDto>>> GetAllAsync()
        {
            var categories = await _context.Categories
            .AsNoTracking()
            .OrderBy(c =>c.Name)
            .ProjectTo<CategoryDto>(_mapper.ConfigurationProvider)
            .ToListAsync();

            return ApiResponse<List<CategoryDto>>.Ok(categories, "Categories retrieved succesfully");
        }

        public async Task<ApiResponse<CategoryDto>> UpdateAsync(Guid id, UpdateCategoryDto dto)
        {
            var ExistingCategory = await _context.Categories
            .FirstOrDefaultAsync(c =>c.Id == id);

            if(ExistingCategory is null)
            {
                return ApiResponse<CategoryDto>.NotFound($"A category with  '{id}' was not found.");
            } 

            var nameTaken = await _context
            .Categories.AnyAsync(c => c.Name == dto.Name && c.Id !=id);

            if(nameTaken)
            return ApiResponse<CategoryDto>.Conflict($"A category with  '{dto.Name}' already exists.");

             _mapper.Map(dto, ExistingCategory);

            ExistingCategory.UpdatedAt = DateTime.UtcNow;
            await _context.SaveChangesAsync();
            return ApiResponse<CategoryDto>.Ok(_mapper.Map<CategoryDto>(ExistingCategory), "Category updated succesfully");
            

        }

        public async Task<ApiResponse<bool>> DeleteAsync(Guid id)
        {
            var ExistingCategory = await _context.Categories
           .FirstOrDefaultAsync(c => c.Id == id);

            if (ExistingCategory is null)
            {
                return ApiResponse<bool>.NotFound($"A category with  '{id}' was not found.");
            }

            var HasEvent = await _context.Events.AnyAsync(e =>e.CategoryId == id);
            if(HasEvent)
            return ApiResponse<bool>.Conflict(" sorry, you cannot delete a category that has events");

            _context.Categories.Remove(ExistingCategory);

            await _context.SaveChangesAsync();

            return ApiResponse<bool>.Ok(true, "Category deleted succesfully.");
        }
    }
}