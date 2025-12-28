using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PRN232_News_Project.DTOs;
using PRN232_News_Project.Interfaces;

namespace PRN232_News_Project.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TagsController : ControllerBase
    {
        private readonly ITagService _tagService;

        public TagsController(ITagService tagService)
        {
            _tagService = tagService;
        }

        // GET: api/Tags
        [HttpGet]
        public async Task<ActionResult<IEnumerable<TagDTO>>> GetTags()
        {
            var tags = await _tagService.GetAllTagsAsync();
            return Ok(tags);
        }

        // GET: api/Tags/5
        [HttpGet("{id}")]
        public async Task<ActionResult<TagDTO>> GetTag(int id)
        {
            var tag = await _tagService.GetTagByIdAsync(id);

            if (tag == null)
            {
                return NotFound();
            }

            return Ok(tag);
        }

        // GET: api/Tags/WithPostCount
        [HttpGet("WithPostCount")]
        public async Task<ActionResult<IEnumerable<TagDTO>>> GetTagsWithPostCount()
        {
            var tags = await _tagService.GetTagsWithPostCountAsync();
            return Ok(tags);
        }

        // GET: api/Tags/Popular/5
        [HttpGet("Popular/{count}")]
        public async Task<ActionResult<IEnumerable<TagDTO>>> GetPopularTags(int count)
        {
            if (count <= 0)
            {
                count = 10; // Mặc định lấy 10 tag phổ biến nhất
            }

            var tags = await _tagService.GetPopularTagsAsync(count);
            return Ok(tags);
        }

        // PUT: api/Tags
        [HttpPut]
        [Authorize(Roles = "Admin,Manager")]
        public async Task<IActionResult> PutTag(TagUpdateDTO tagDto)
        {
            if (!await _tagService.TagExistsAsync(tagDto.TagId))
            {
                return NotFound();
            }

            if (await _tagService.TagNameExistsAsync(tagDto.Name))
            {
                return BadRequest("Tên thẻ đã tồn tại");
            }

            var updatedTag = await _tagService.UpdateTagAsync(tagDto);
            return Ok(updatedTag);
        }

        // POST: api/Tags
        [HttpPost]
        [Authorize(Roles = "Admin,Manager")]
        public async Task<ActionResult<TagDTO>> PostTag(TagCreateDTO tagDto)
        {
            if (await _tagService.TagNameExistsAsync(tagDto.Name))
            {
                return BadRequest("Tên thẻ đã tồn tại");
            }

            var createdTag = await _tagService.CreateTagAsync(tagDto);
            return CreatedAtAction(nameof(GetTag), new { id = createdTag.TagId }, createdTag);
        }

        // DELETE: api/Tags/5
        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin,Manager")]
        public async Task<IActionResult> DeleteTag(int id)
        {
            if (!await _tagService.TagExistsAsync(id))
            {
                return NotFound();
            }

            var result = await _tagService.DeleteTagAsync(id);
            if (!result)
            {
                return BadRequest("Không thể xóa thẻ này");
            }

            return NoContent();
        }
    }
} 