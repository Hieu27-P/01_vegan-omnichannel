using MenuSerivce.API.Data;
using MenuSerivce.API.DTOs.Products;
using MenuSerivce.API.Enums;
using MenuService.API.DTOs.Products;
using MenuService.API.Utils;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace MenuSerivce.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductsController : ControllerBase
    {
        private readonly MenuDbContext _context;

        public ProductsController(MenuDbContext context)
        {
            _context = context;
        }

        // 1. READ ALL (Có lọc theo danh mục, trạng thái hoặc từ khóa tìm kiếm cho thu ngân)
        // GET: api/Products?categoryId=1&status=Available&search=pho
        [HttpGet]
        public async Task<ActionResult<IEnumerable<ProductResponseDto>>> GetAll(
            [FromQuery] long? categoryId,
            [FromQuery] ProductStatus? status,
            [FromQuery] string? search)
        {
            var query = _context.Products
                .AsNoTracking()
                .Include(p => p.Category)
                .AsQueryable();

            if (categoryId.HasValue)
                query = query.Where(p => p.CategoryId == categoryId.Value);

            if (status.HasValue)
            {
                var statusStr = status.Value.ToString();
                query = query.Where(p => p.Status == statusStr);
            }

            if (!string.IsNullOrWhiteSpace(search))
            {
                var keyword = search.Trim().ToLower();
                query = query.Where(p =>
                    p.Name.ToLower().Contains(keyword) ||
                    (p.Code != null && p.Code.ToLower().Contains(keyword)));
            }

            var products = await query
                .OrderByDescending(p => p.CreatedAt)
                .ToListAsync();

            return Ok(products.Select(p => p.ToResponseDto()));
        }

        // 2. READ BY ID
        // GET: api/Products/5
        [HttpGet("{id:long}")]
        public async Task<ActionResult<ProductResponseDto>> GetById(long id)
        {
            var product = await _context.Products
                .AsNoTracking()
                .Include(p => p.Category)
                .FirstOrDefaultAsync(p => p.Id == id);

            if (product == null)
                return NotFound(new { Message = $"Không tìm thấy món ăn có ID = {id}" });

            return Ok(product.ToResponseDto());
        }

        // 3. CREATE (Tự động kiểm tra CategoryId và sinh Code món nhanh)
        // POST: api/Products
        [HttpPost]
        public async Task<ActionResult<ProductResponseDto>> Create([FromBody] CreateProductDto dto)
        {
            var category = await _context.Categories.FindAsync(dto.CategoryId);
            if (category == null)
                return BadRequest(new { Message = "Danh mục không tồn tại" });

            var entity = dto.ToEntity();

            _context.Products.Add(entity);
            await _context.SaveChangesAsync(); // Lưu lần 1 để DB cấp phát Id tự tăng

            // Tự động sinh mã món nhanh dựa trên Id
            entity.Code = ProductCodeHelper.GenerateCode(entity.Name);
            await _context.SaveChangesAsync();

            return CreatedAtAction(
                nameof(GetById),
                new { id = entity.Id },
                entity.ToResponseDto(category.Name)
            );
        }

        // 4. UPDATE
        // PUT: api/Products/5
        [HttpPut("{id:long}")]
        public async Task<IActionResult> Update(long id, [FromBody] UpdateProductDto dto)
        {
            var entity = await _context.Products.FindAsync(id);
            if (entity == null)
                return NotFound(new { Message = $"Không tìm thấy món ăn có ID = {id}" });

            if (entity.CategoryId != dto.CategoryId)
            {
                var categoryExists = await _context.Categories.AnyAsync(c => c.Id == dto.CategoryId);
                if (!categoryExists)    
                    return BadRequest(new { Message = "Danh mục mới không tồn tại" });
            }

            entity.UpdateFromDto(dto);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        // 5. UPDATE STATUS NHANH (Báo hết món / Mở bán lại ngay trên màn hình POS/KDS)
        // PATCH: api/Products/5/status
        [HttpPatch("{id:long}/status")]
        public async Task<IActionResult> UpdateStatus(long id, [FromBody] ProductStatus status)
        {
            var entity = await _context.Products.FindAsync(id);
            if (entity == null)
                return NotFound(new { Message = $"Không tìm thấy món ăn có ID = {id}" });

            entity.Status = status.ToString();
            entity.UpdatedAt = DateTime.UtcNow;
            await _context.SaveChangesAsync();

            return NoContent();
        }

        // 6. DELETE (Xóa mềm bằng cách chuyển sang Inactive để không hỏng lịch sử hóa đơn cũ)
        // DELETE: api/Products/5
        [HttpDelete("{id:long}")]
        public async Task<IActionResult> Delete(long id)
        {
            var entity = await _context.Products.FindAsync(id);
            if (entity == null)
                return NotFound(new { Message = $"Không tìm thấy món ăn có ID = {id}" });

            // Nên chuyển sang Inactive thay vì xóa cứng (Remove) vì bảng OrderItems có thể đang tham chiếu tới ProductId này
            entity.Status = ProductStatus.Inactive.ToString();
            entity.UpdatedAt = DateTime.UtcNow;
            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}