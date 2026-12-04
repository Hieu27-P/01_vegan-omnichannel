using MenuSerivce.API.Data;
using MenuSerivce.API.DTOs.Categories;
using MenuSerivce.API.Enums;
using MenuService.API.DTOs.Categories;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace MenuService.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CategoriesController : ControllerBase
    {
        private readonly MenuDbContext _context;

        public CategoriesController(MenuDbContext context)
        {
            _context = context;
        }

        // 1. READ ALL (Sắp xếp theo DisplayOrder tăng dần để hiển thị tab danh mục trên POS)
        // GET: api/Categories?status=Active&search=mon
        [HttpGet]
        public async Task<ActionResult<IEnumerable<CategoryResponseDto>>> GetAll(
            [FromQuery] CategoryStatus? status,
            [FromQuery] string? search)
        {
            var query = _context.Categories
                .AsNoTracking()
                .Include(c => c.Products)
                .AsQueryable();

            if (status.HasValue)
            {
                var statusStr = status.Value.ToString();
                query = query.Where(c => c.Status == statusStr);
            }
            else
            {
                // Mặc định ẩn danh mục Inactive trên màn hình chính POS và Admin
                var inactiveStr = CategoryStatus.Inactive.ToString();
                query = query.Where(c => c.Status != inactiveStr);
            }

            if (!string.IsNullOrWhiteSpace(search))
            {
                var keyword = search.Trim().ToLower();
                query = query.Where(c => c.Name.ToLower().Contains(keyword));
            }

            var categories = await query
                .OrderBy(c => c.DisplayOrder)
                .ThenBy(c => c.Name)
                .ToListAsync();

            return Ok(categories.Select(c => c.ToResponseDto()));
        }

        // 2. READ BY ID
        // GET: api/Categories/5
        [HttpGet("{id:long}")]
        public async Task<ActionResult<CategoryResponseDto>> GetById(long id)
        {
            var category = await _context.Categories
                .AsNoTracking()
                .Include(c => c.Products)
                .FirstOrDefaultAsync(c => c.Id == id);

            if (category == null)
                return NotFound(new { Message = $"Không tìm thấy danh mục có ID = {id}" });

            return Ok(category.ToResponseDto());
        }

        // 3. CREATE
        // POST: api/Categories
        [HttpPost]
        public async Task<ActionResult<CategoryResponseDto>> Create([FromBody] CreateCategoryDto dto)
        {
            var normalizedName = dto.Name.Trim().ToLower();
            var isDuplicate = await _context.Categories
                .AnyAsync(c => c.Name.ToLower() == normalizedName);

            if (isDuplicate)
                return BadRequest(new { Message = "Tên danh mục đã tồn tại" });

            var entity = dto.ToEntity();

            _context.Categories.Add(entity);
            await _context.SaveChangesAsync();

            return CreatedAtAction(
                nameof(GetById),
                new { id = entity.Id },
                entity.ToResponseDto()
            );
        }

        // 4. UPDATE
        // PUT: api/Categories/5
        [HttpPut("{id:long}")]
        public async Task<IActionResult> Update(long id, [FromBody] UpdateCategoryDto dto)
        {
            var entity = await _context.Categories.FindAsync(id);
            if (entity == null)
                return NotFound(new { Message = $"Không tìm thấy danh mục có ID = {id}" });

            var normalizedName = dto.Name.Trim().ToLower();
            var isDuplicate = await _context.Categories
                .AnyAsync(c => c.Id != id && c.Name.ToLower() == normalizedName);

            if (isDuplicate)
                return BadRequest(new { Message = "Tên danh mục đã tồn tại" });

            entity.UpdateFromDto(dto);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        // 5. UPDATE STATUS NHANH (Ngừng hoạt động / Kích hoạt lại danh mục)
        // PATCH: api/Categories/5/status
        [HttpPatch("{id:long}/status")]
        public async Task<IActionResult> UpdateStatus(long id, [FromBody] CategoryStatus status)
        {
            var entity = await _context.Categories.FindAsync(id);
            if (entity == null)
                return NotFound(new { Message = $"Không tìm thấy danh mục có ID = {id}" });

            entity.Status = status.ToString();
            entity.UpdatedAt = DateTime.UtcNow;
            await _context.SaveChangesAsync();

            return NoContent();
        }

        // 6. DELETE (Chặn xóa cứng nếu danh mục đang chứa món ăn)
        // DELETE: api/Categories/5
        [HttpDelete("{id:long}")]
        public async Task<IActionResult> Delete(long id)
        {
            var entity = await _context.Categories
                .Include(c => c.Products)
                .FirstOrDefaultAsync(c => c.Id == id);

            if (entity == null)
                return NotFound(new { Message = $"Không tìm thấy danh mục có ID = {id}" });

            if (entity.Products.Any())
                return BadRequest(new { Message = "Không thể xóa danh mục đang có món ăn. Hãy chuyển sang trạng thái Inactive hoặc chuyển món sang danh mục khác trước." });

            _context.Categories.Remove(entity);
            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}