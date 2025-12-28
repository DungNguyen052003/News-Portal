using Microsoft.EntityFrameworkCore;
using PRN232_News_Project.Data;
using PRN232_News_Project.DTOs;
using PRN232_News_Project.Interfaces;
using PRN232_News_Project.Models;
using System.Linq.Expressions;

namespace PRN232_News_Project.Repositories
{
    public class PostRepository : GenericRepository<Post>, IPostRepository
    {
        public PostRepository(ApplicationDbContext context) : base(context)
        {
        }

        public async Task<Post?> GetPostWithDetailsAsync(int id)
        {
            return await _context.Posts
                .Include(p => p.Author)
                .Include(p => p.Category)
                .Include(p => p.PostTags)
                    .ThenInclude(pt => pt.Tag)
                .Include(p => p.Images)
                .Include(p => p.Likes)
                .Include(p => p.Comments)
                .FirstOrDefaultAsync(p => p.PostId == id);
        }

        public async Task<IEnumerable<Post>> GetPostsByAuthorIdAsync(string authorId)
        {
            return await _context.Posts
                .Include(p => p.Author)
                .Include(p => p.Category)
                .Include(p => p.PostTags)
                    .ThenInclude(pt => pt.Tag)
                .Include(p => p.Images)
                .Include(p => p.Likes)
                .Include(p => p.Comments)
                .Where(p => p.AuthorId == authorId)
                .OrderByDescending(p => p.CreatedAt)
                .ToListAsync();
        }

        public async Task<IEnumerable<Post>> GetPostsByCategoryIdAsync(int categoryId)
        {
            return await _context.Posts
                .Include(p => p.Author)
                .Include(p => p.Category)
                .Include(p => p.PostTags)
                    .ThenInclude(pt => pt.Tag)
                .Include(p => p.Images)
                .Include(p => p.Likes)
                .Include(p => p.Comments)
                .Where(p => p.CategoryId == categoryId && p.IsPublished)
                .OrderByDescending(p => p.CreatedAt)
                .ToListAsync();
        }

        public async Task<IEnumerable<Post>> GetPostsByTagIdAsync(int tagId)
        {
            return await _context.Posts
                .Include(p => p.Author)
                .Include(p => p.Category)
                .Include(p => p.PostTags)
                    .ThenInclude(pt => pt.Tag)
                .Include(p => p.Images)
                .Include(p => p.Likes)
                .Include(p => p.Comments)
                .Where(p => p.PostTags.Any(pt => pt.TagId == tagId) && p.IsPublished)
                .OrderByDescending(p => p.CreatedAt)
                .ToListAsync();
        }

        public async Task<(IEnumerable<Post> Posts, int TotalCount)> GetFilteredPostsAsync(PostFilterDTO filter)
        {
            IQueryable<Post> query = _context.Posts
                .Include(p => p.Author)
                .Include(p => p.Category)
                .Include(p => p.PostTags)
                    .ThenInclude(pt => pt.Tag)
                .Include(p => p.Images)
                .Include(p => p.Likes)
                .Include(p => p.Comments);

            // Apply filters
            if (!string.IsNullOrEmpty(filter.SearchTerm))
            {
                string searchTerm = filter.SearchTerm.ToLower();
                query = query.Where(p => p.Title.ToLower().Contains(searchTerm) || 
                                        p.Content.ToLower().Contains(searchTerm));
            }

            if (filter.CategoryId.HasValue)
            {
                query = query.Where(p => p.CategoryId == filter.CategoryId.Value);
            }

            if (filter.TagId.HasValue)
            {
                query = query.Where(p => p.PostTags.Any(pt => pt.TagId == filter.TagId.Value));
            }

            // Xử lý TagIds (multiple tags)
            if (filter.TagIds != null && filter.TagIds.Any())
            {
                var tagIntIds = new List<int>();
                foreach (var tagIdStr in filter.TagIds)
                {
                    if (int.TryParse(tagIdStr, out int tagIdInt))
                    {
                        tagIntIds.Add(tagIdInt);
                    }
                }
                
                if (tagIntIds.Any())
                {
                    query = query.Where(p => p.PostTags.Any(pt => tagIntIds.Contains(pt.TagId)));
                }
            }

            if (!string.IsNullOrEmpty(filter.AuthorId))
            {
                query = query.Where(p => p.AuthorId == filter.AuthorId);
            }

            if (filter.IsPublished.HasValue)
            {
                query = query.Where(p => p.IsPublished == filter.IsPublished.Value);
            }

            if (filter.FromDate.HasValue)
            {
                query = query.Where(p => p.CreatedAt >= filter.FromDate.Value);
            }

            if (filter.ToDate.HasValue)
            {
                query = query.Where(p => p.CreatedAt <= filter.ToDate.Value);
            }

            // Get total count
            int totalCount = await query.CountAsync();

            // Apply sorting
            query = ApplySorting(query, filter.SortBy, filter.SortDesc);

            // Apply pagination
            query = query.Skip((filter.Page - 1) * filter.PageSize).Take(filter.PageSize);

            // Execute query
            var posts = await query.ToListAsync();

            return (posts, totalCount);
        }

        private IQueryable<Post> ApplySorting(IQueryable<Post> query, string sortBy, bool sortDesc)
        {
            Expression<Func<Post, object>> keySelector = sortBy?.ToLower() switch
            {
                "title" => p => p.Title,
                "category" => p => p.Category.Name,
                "author" => p => p.Author.UserName,
                "likes" => p => p.Likes.Count,
                "comments" => p => p.Comments.Count,
                "updatedat" => p => p.UpdatedAt ?? p.CreatedAt,
                _ => p => p.CreatedAt
            };

            return sortDesc ? query.OrderByDescending(keySelector) : query.OrderBy(keySelector);
        }

        public async Task AddPostTagsAsync(int postId, List<int> tagIds)
        {
            var post = await _context.Posts.FindAsync(postId);
            if (post == null)
            {
                throw new KeyNotFoundException($"Post with ID {postId} not found.");
            }

            foreach (var tagId in tagIds)
            {
                var tag = await _context.Tags.FindAsync(tagId);
                if (tag != null)
                {
                    _context.PostTags.Add(new PostTag
                    {
                        PostId = postId,
                        TagId = tagId
                    });
                }
            }

            await _context.SaveChangesAsync();
        }

        public async Task UpdatePostTagsAsync(int postId, List<int> tagIds)
        {
            var post = await _context.Posts
                .Include(p => p.PostTags)
                .FirstOrDefaultAsync(p => p.PostId == postId);

            if (post == null)
            {
                throw new KeyNotFoundException($"Post with ID {postId} not found.");
            }

            // Remove existing tags
            _context.PostTags.RemoveRange(post.PostTags);

            // Add new tags
            foreach (var tagId in tagIds)
            {
                var tag = await _context.Tags.FindAsync(tagId);
                if (tag != null)
                {
                    _context.PostTags.Add(new PostTag
                    {
                        PostId = postId,
                        TagId = tagId
                    });
                }
            }

            await _context.SaveChangesAsync();
        }

        public async Task<bool> IsPostAuthorAsync(int postId, string userId)
        {
            var post = await _context.Posts.FindAsync(postId);
            return post != null && post.AuthorId == userId;
        }

        public async Task<int> GetPostsCountAsync()
        {
            return await _context.Posts.CountAsync();
        }

        public async Task<int> GetPostsCountByAuthorAsync(string authorId)
        {
            return await _context.Posts.CountAsync(p => p.AuthorId == authorId);
        }

        public async Task<int> GetPostsCountByCategoryAsync(int categoryId)
        {
            return await _context.Posts.CountAsync(p => p.CategoryId == categoryId);
        }

        // Các phương thức làm việc với ảnh
        public async Task<List<PostImage>> GetPostImagesAsync(int postId)
        {
            return await _context.PostImages
                .Where(i => i.PostId == postId)
                .OrderByDescending(i => i.IsDefault)
                .ThenBy(i => i.CreatedAt)
                .ToListAsync();
        }

        public async Task<PostImage?> GetPostImageByIdAsync(int imageId)
        {
            return await _context.PostImages.FindAsync(imageId);
        }

        public async Task<PostImage?> GetDefaultImageAsync(int postId)
        {
            return await _context.PostImages
                .Where(i => i.PostId == postId && i.IsDefault)
                .FirstOrDefaultAsync();
        }

        public async Task AddPostImageAsync(PostImage image)
        {
            await _context.PostImages.AddAsync(image);
        }

        public async Task UpdatePostImageAsync(PostImage image)
        {
            _context.Entry(image).State = EntityState.Modified;
        }

        public async Task DeletePostImageAsync(PostImage image)
        {
            _context.PostImages.Remove(image);
        }

        public async Task SetDefaultImageAsync(int postId, int imageId)
        {
            // Đặt tất cả ảnh của post thành không phải mặc định
            var images = await _context.PostImages
                .Where(i => i.PostId == postId)
                .ToListAsync();

            foreach (var image in images)
            {
                image.IsDefault = (image.PostImageId == imageId);
                _context.Entry(image).State = EntityState.Modified;
            }
        }

        public async Task<List<Post>> GetAllPostsWithDetailsAsync()
        {
            return await _context.Posts
                .Include(p => p.Author)
                .Include(p => p.Category)
                .Include(p => p.PostTags)
                    .ThenInclude(pt => pt.Tag)
                .Include(p => p.Images)
                .Include(p => p.Likes)
                .Include(p => p.Comments)
                .Where(p => p.IsPublished) // Chỉ lấy posts đã published
                .ToListAsync();
        }

        public IQueryable<Post> GetAllPostsQueryable()
        {
            return _context.Posts
                .Include(p => p.Author)
                .Include(p => p.Category)
                .Include(p => p.PostTags)
                    .ThenInclude(pt => pt.Tag)
                .Include(p => p.Images)
                .Include(p => p.Likes)
                .Include(p => p.Comments)
                .Where(p => p.IsPublished) // Chỉ lấy posts đã published
                .OrderByDescending(p => p.CreatedAt); // Sắp xếp theo mới nhất
        }
    }
} 