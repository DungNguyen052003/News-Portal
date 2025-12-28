using AutoMapper;
using PRN232_News_Project.DTOs;
using PRN232_News_Project.Interfaces;
using PRN232_News_Project.Models;

namespace PRN232_News_Project.Services
{
    public class TagService : ITagService
    {
        private readonly ITagRepository _tagRepository;
        private readonly IMapper _mapper;

        public TagService(ITagRepository tagRepository, IMapper mapper)
        {
            _tagRepository = tagRepository;
            _mapper = mapper;
        }

        public async Task<IEnumerable<TagDTO>> GetAllTagsAsync()
        {
            var tags = await _tagRepository.GetAllAsync();
            return _mapper.Map<IEnumerable<TagDTO>>(tags);
        }

        public async Task<TagDTO?> GetTagByIdAsync(int id)
        {
            var tag = await _tagRepository.GetByIdAsync(id);
            return tag != null ? _mapper.Map<TagDTO>(tag) : null;
        }

        public async Task<TagDTO> CreateTagAsync(TagCreateDTO tagDto)
        {
            var tag = _mapper.Map<Tag>(tagDto);
            await _tagRepository.AddAsync(tag);
            await _tagRepository.SaveChangesAsync();
            return _mapper.Map<TagDTO>(tag);
        }

        public async Task<TagDTO?> UpdateTagAsync(TagUpdateDTO tagDto)
        {
            var existingTag = await _tagRepository.GetByIdAsync(tagDto.TagId);
            if (existingTag == null)
            {
                return null;
            }

            _mapper.Map(tagDto, existingTag);
            await _tagRepository.UpdateAsync(existingTag);
            await _tagRepository.SaveChangesAsync();
            return _mapper.Map<TagDTO>(existingTag);
        }

        public async Task<bool> DeleteTagAsync(int id)
        {
            var tag = await _tagRepository.GetByIdAsync(id);
            if (tag == null)
            {
                return false;
            }

            await _tagRepository.DeleteAsync(id);
            await _tagRepository.SaveChangesAsync();
            return true;
        }

        public async Task<bool> TagExistsAsync(int id)
        {
            return await _tagRepository.ExistsAsync(t => t.TagId == id);
        }

        public async Task<bool> TagNameExistsAsync(string name)
        {
            return await _tagRepository.ExistsAsync(t => t.Name.ToLower() == name.ToLower());
        }

        public async Task<IEnumerable<TagDTO>> GetTagsWithPostCountAsync()
        {
            var tags = await _tagRepository.GetTagsWithPostCountAsync();
            return _mapper.Map<IEnumerable<TagDTO>>(tags);
        }

        public async Task<IEnumerable<TagDTO>> GetPopularTagsAsync(int count)
        {
            var tags = await _tagRepository.GetPopularTagsAsync(count);
            return _mapper.Map<IEnumerable<TagDTO>>(tags);
        }
    }
} 