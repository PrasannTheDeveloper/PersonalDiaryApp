using ApiWithJwt.Data;
using ApiWithJwt.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace ApiWithJwt.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class DiaryController : ControllerBase
    {
        private readonly ApplicationDbContext _context;
        private readonly IWebHostEnvironment _env;

        public DiaryController(ApplicationDbContext context, IWebHostEnvironment env)
        {
            _context = context;
            _env = env;
        }

        [HttpPost("create")]
        public async Task<IActionResult> AddEntry([FromForm] DiaryEntryDto entryDto)
        {
            try
            {
                var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

                if (string.IsNullOrEmpty(userId))
                {
                    return Unauthorized("User not found");
                }

                var entry = new DiaryEntry
                {
                    Title = entryDto.Title,
                    Content = entryDto.Content,
                    UserId = userId,
                    CreatedAt = DateTime.Now,
                    LastModifiedAt = DateTime.Now,
                    Images = new List<DiaryImage>(),
                    HashTags = entryDto.HashTags?.Select(tag => new HashTag {Tag = tag}).ToList()
                };

                if (entryDto.Images != null && entryDto.Images.Count > 0)
                {
                    var uploadsFolder = Path.Combine(_env.WebRootPath, "diary-images");
                    Directory.CreateDirectory(uploadsFolder);

                    foreach (var image in entryDto.Images)
                    {
                        var fileName = Guid.NewGuid().ToString() + Path.GetExtension(image.FileName);
                        var filePath = Path.Combine(uploadsFolder, fileName);

                        using (var stream = new FileStream(filePath, FileMode.Create))
                        {
                            await image.CopyToAsync(stream);
                        }

                        entry.Images.Add(new DiaryImage
                        {
                            ImageUrl = $"/diary-images/{fileName}"
                        });
                    }
                }

                _context.DiaryEntries.Add(entry);
                await _context.SaveChangesAsync();

                return Ok(new { message = "Diary entry created successfully", entry });
            }
            catch (Exception ex)
            {
                return BadRequest($"Error creating diary entry: {ex.Message}");
            }
        }

        [HttpGet]
        public IActionResult GetEntries()
        {
            try
            {
                var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

                if (string.IsNullOrEmpty(userId))
                {
                    return Unauthorized("User not found");
                }

                var entries = _context.DiaryEntries
                    .Where(x => x.UserId == userId)
                    .Include(e => e.Images)
                    .Include(e => e.HashTags)
                    .OrderByDescending(x => x.CreatedAt)
                    .Select(x => new
                    {
                        x.Id,
                        x.Title,
                        x.Content,
                        x.CreatedAt,
                        x.LastModifiedAt,
                        Images = x.Images.Select(img => img.ImageUrl),
                        HashTags = x.HashTags.Select(x => x.Tag)
                    })
                    .ToList();

                return Ok(entries);
            }
            catch (Exception ex)
            {
                return BadRequest($"Error getting diary entries: {ex.Message}");
            }
        }
        [HttpDelete("delete/{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (userId == null)
            {
                return Unauthorized("User not found");
            }

            var existingEntry = await _context.DiaryEntries
                .Where(e => e.UserId == userId)
                .FirstOrDefaultAsync(e => e.Id == id);

            if (existingEntry == null)
            {
                return NotFound("Diary entry not found");
            }

            if (existingEntry.Images != null && existingEntry.Images.Count > 0)
            {
                foreach (var img in existingEntry.Images)
                {
                    var imagePath = Path.Combine(_env.WebRootPath, img.ImageUrl.TrimStart('/'));
                    if (System.IO.File.Exists(imagePath))
                    {
                        System.IO.File.Delete(imagePath);
                    }
                }
            }

            _context.DiaryEntries.Remove(existingEntry);
            await _context.SaveChangesAsync();

            return Ok("Entry deleted successfully");
        }
        [HttpGet("{id}")]
        public async Task<IActionResult> Details(int id)
        {
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (userId == null)
            {
                return Unauthorized("userid not found");
            }
            var existingEntry = await _context.DiaryEntries
                .Where(u => u.UserId == userId)
                .Include(e => e.Images)
                .Include(e => e.HashTags)
                .FirstOrDefaultAsync(i => i.Id == id);
            if (existingEntry == null)
            {
                return NotFound("Diary Entry Not Found");
            }
            return Ok(existingEntry);
        }            
    }
}
