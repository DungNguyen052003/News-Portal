using AutoMapper;
using Microsoft.AspNetCore.Identity;
using PRN232_News_Project.DTOs;
using PRN232_News_Project.Interfaces;
using PRN232_News_Project.Models;

namespace PRN232_News_Project.Services
{
    public class PostService : IPostService
    {
        private readonly IPostRepository _postRepository;
        private readonly ITagRepository _tagRepository;
        private readonly ICategoryRepository _categoryRepository;
        private readonly IPostImageRepository _postImageRepository;
        private readonly UserManager<IdentityUser> _userManager;
        private readonly IMapper _mapper;

        public PostService(
            IPostRepository postRepository,
            ITagRepository tagRepository,
            ICategoryRepository categoryRepository,
            IPostImageRepository postImageRepository,
            UserManager<IdentityUser> userManager,
            IMapper mapper)
        {
            _postRepository = postRepository;
            _tagRepository = tagRepository;
            _categoryRepository = categoryRepository;
            _postImageRepository = postImageRepository;
            _userManager = userManager;
            _mapper = mapper;
        }

        public async Task<PagedResultDTO<PostDTO>> GetAllPostsAsync(PostFilterDTO filter)
        {
            var (posts, totalCount) = await _postRepository.GetFilteredPostsAsync(filter);
            
            var postDtos = _mapper.Map<List<PostDTO>>(posts);
            
            return new PagedResultDTO<PostDTO>
            {
                Items = postDtos,
                TotalItems = totalCount,
                PageIndex = filter.Page,
                PageSize = filter.PageSize
            };
        }

        public async Task<PostDTO?> GetPostByIdAsync(int id)
        {
            var post = await _postRepository.GetPostWithDetailsAsync(id);
            return post != null ? _mapper.Map<PostDTO>(post) : null;
        }

        public async Task<IEnumerable<PostDTO>> GetPostsByAuthorIdAsync(string authorId)
        {
            var posts = await _postRepository.GetPostsByAuthorIdAsync(authorId);
            return _mapper.Map<IEnumerable<PostDTO>>(posts);
        }

        public async Task<IEnumerable<PostDTO>> GetPostsByCategoryIdAsync(int categoryId)
        {
            var posts = await _postRepository.GetPostsByCategoryIdAsync(categoryId);
            return _mapper.Map<IEnumerable<PostDTO>>(posts);
        }

        public async Task<IEnumerable<PostDTO>> GetPostsByTagIdAsync(int tagId)
        {
            var posts = await _postRepository.GetPostsByTagIdAsync(tagId);
            return _mapper.Map<IEnumerable<PostDTO>>(posts);
        }

        public async Task<PostDTO> CreatePostAsync(PostCreateDTO postDto, string authorId)
        {
            // Kiểm tra danh mục tồn tại
            var category = await _categoryRepository.GetByIdAsync(postDto.CategoryId);
            if (category == null)
            {
                throw new KeyNotFoundException($"Category with ID {postDto.CategoryId} not found.");
            }

            // Kiểm tra có ít nhất một ảnh
            if (postDto.Images == null || !postDto.Images.Any())
            {
                throw new ArgumentException("Post must have at least one image.");
            }

            // Kiểm tra index ảnh mặc định hợp lệ
            if (postDto.DefaultImageIndex < 0 || postDto.DefaultImageIndex >= postDto.Images.Count)
            {
                throw new ArgumentException("Invalid default image index.");
            }

            // Tạo post mới
            var post = _mapper.Map<Post>(postDto);
            post.AuthorId = authorId;
            post.CreatedAt = DateTime.Now;

            await _postRepository.AddAsync(post);
            await _postRepository.SaveChangesAsync();

            // Thêm tags cho post
            if (postDto.TagIds.Any())
            {
                await _postRepository.AddPostTagsAsync(post.PostId, postDto.TagIds);
            }

            // Thêm ảnh cho post
            for (int i = 0; i < postDto.Images.Count; i++)
            {
                var imageDto = postDto.Images[i];
                var image = new PostImage
                {
                    PostId = post.PostId,
                    ImageUrl = imageDto.ImageUrl,
                    IsDefault = i == postDto.DefaultImageIndex,
                    CreatedAt = DateTime.Now
                };
                await _postRepository.AddPostImageAsync(image);
            }

            await _postRepository.SaveChangesAsync();

            // Lấy post đã tạo với đầy đủ thông tin
            var createdPost = await _postRepository.GetPostWithDetailsAsync(post.PostId);
            return _mapper.Map<PostDTO>(createdPost);
        }

        public async Task<PostDTO?> UpdatePostAsync(PostUpdateDTO postDto, string userId)
        {
            var post = await _postRepository.GetByIdAsync(postDto.PostId);
            if (post == null)
            {
                return null;
            }

            // Kiểm tra quyền sửa bài viết
            if (post.AuthorId != userId && !await IsUserAdminOrManagerAsync(userId))
            {
                throw new UnauthorizedAccessException("You don't have permission to update this post.");
            }

            // Kiểm tra danh mục tồn tại
            var category = await _categoryRepository.GetByIdAsync(postDto.CategoryId);
            if (category == null)
            {
                throw new KeyNotFoundException($"Category with ID {postDto.CategoryId} not found.");
            }

            // Skip image validation for update - let user manage their images

            // Cập nhật post
            _mapper.Map(postDto, post);
            post.UpdatedAt = DateTime.Now;

            await _postRepository.UpdateAsync(post);
            
            // Cập nhật tags
            await _postRepository.UpdatePostTagsAsync(post.PostId, postDto.TagIds);
            
            // Cập nhật ảnh
            // 1. Lấy danh sách ảnh hiện tại
            var currentImages = await _postRepository.GetPostImagesAsync(post.PostId);
            
            // 2. Xóa các ảnh được đánh dấu xóa
            foreach (var imageDto in postDto.Images.Where(i => i.IsDelete && i.PostImageId.HasValue))
            {
                var imageToDelete = currentImages.FirstOrDefault(i => i.PostImageId == imageDto.PostImageId);
                if (imageToDelete != null)
                {
                    await _postRepository.DeletePostImageAsync(imageToDelete);
                }
            }
            
            // 3. Cập nhật các ảnh hiện có và thêm ảnh mới
            foreach (var imageDto in postDto.Images.Where(i => !i.IsDelete))
            {
                if (imageDto.PostImageId.HasValue)
                {
                    // Cập nhật ảnh hiện có
                    var imageToUpdate = currentImages.FirstOrDefault(i => i.PostImageId == imageDto.PostImageId);
                    if (imageToUpdate != null)
                    {
                        imageToUpdate.ImageUrl = imageDto.ImageUrl;
                        await _postRepository.UpdatePostImageAsync(imageToUpdate);
                    }
                }
                else
                {
                    // Thêm ảnh mới
                    var newImage = new PostImage
                    {
                        PostId = post.PostId,
                        ImageUrl = imageDto.ImageUrl,
                        IsDefault = false,
                        CreatedAt = DateTime.Now
                    };
                    await _postRepository.AddPostImageAsync(newImage);
                }
            }
            
            // 4. Đặt ảnh mặc định
            await _postRepository.SetDefaultImageAsync(post.PostId, postDto.DefaultImageId);
            
            await _postRepository.SaveChangesAsync();

            // Lấy post đã cập nhật với đầy đủ thông tin
            var updatedPost = await _postRepository.GetPostWithDetailsAsync(post.PostId);
            return _mapper.Map<PostDTO>(updatedPost);
        }

        public async Task<bool> DeletePostAsync(int id, string userId)
        {
            var post = await _postRepository.GetByIdAsync(id);
            if (post == null)
            {
                return false;
            }

            // Kiểm tra quyền xóa bài viết
            if (post.AuthorId != userId && !await IsUserAdminOrManagerAsync(userId))
            {
                throw new UnauthorizedAccessException("You don't have permission to delete this post.");
            }

            // Soft delete: Cập nhật IsPublished = false
            post.IsPublished = false;
            post.UpdatedAt = DateTime.Now;

            await _postRepository.UpdateAsync(post);
            await _postRepository.SaveChangesAsync();

            return true;
        }

        public async Task<bool> TogglePostPublishStatusAsync(int id, string userId)
        {
            var post = await _postRepository.GetByIdAsync(id);
            if (post == null)
            {
                return false;
            }

            // Kiểm tra quyền thay đổi trạng thái bài viết
            if (post.AuthorId != userId && !await IsUserAdminOrManagerAsync(userId))
            {
                throw new UnauthorizedAccessException("You don't have permission to change this post's status.");
            }

            // Toggle trạng thái IsPublished
            post.IsPublished = !post.IsPublished;
            post.UpdatedAt = DateTime.Now;

            await _postRepository.UpdateAsync(post);
            await _postRepository.SaveChangesAsync();

            return true;
        }

        public async Task<bool> IsPostAuthorAsync(int postId, string userId)
        {
            return await _postRepository.IsPostAuthorAsync(postId, userId);
        }

        public async Task<int> GetPostsCountAsync()
        {
            return await _postRepository.GetPostsCountAsync();
        }

        public async Task<int> GetPostsCountByAuthorAsync(string authorId)
        {
            return await _postRepository.GetPostsCountByAuthorAsync(authorId);
        }

        public async Task<int> GetPostsCountByCategoryAsync(int categoryId)
        {
            return await _postRepository.GetPostsCountByCategoryAsync(categoryId);
        }

        // Các phương thức xử lý ảnh
        public async Task<List<PostImageDTO>> GetPostImagesAsync(int postId)
        {
            var images = await _postRepository.GetPostImagesAsync(postId);
            return _mapper.Map<List<PostImageDTO>>(images);
        }

        public async Task<PostImageDTO?> GetDefaultImageAsync(int postId)
        {
            var defaultImage = await _postRepository.GetDefaultImageAsync(postId);
            return defaultImage != null ? _mapper.Map<PostImageDTO>(defaultImage) : null;
        }

        public async Task<PostImageDTO> AddPostImageAsync(int postId, PostImageCreateDTO imageDto)
        {
            // Kiểm tra post tồn tại
            var post = await _postRepository.GetByIdAsync(postId);
            if (post == null)
            {
                throw new KeyNotFoundException($"Post with ID {postId} not found.");
            }

            var image = new PostImage
            {
                PostId = postId,
                ImageUrl = imageDto.ImageUrl,
                IsDefault = false,
                CreatedAt = DateTime.Now
            };

            await _postRepository.AddPostImageAsync(image);
            await _postRepository.SaveChangesAsync();

            return _mapper.Map<PostImageDTO>(image);
        }

        public async Task<bool> UpdatePostImageAsync(int postId, PostImageUpdateDTO imageDto, string userId)
        {
            // Kiểm tra post tồn tại và quyền
            var post = await _postRepository.GetByIdAsync(postId);
            if (post == null)
            {
                return false;
            }

            // Kiểm tra quyền sửa bài viết
            if (post.AuthorId != userId && !await IsUserAdminOrManagerAsync(userId))
            {
                throw new UnauthorizedAccessException("You don't have permission to update this post's images.");
            }

            // Kiểm tra ảnh tồn tại
            if (!imageDto.PostImageId.HasValue)
            {
                return false;
            }

            var image = await _postRepository.GetPostImageByIdAsync(imageDto.PostImageId.Value);
            if (image == null || image.PostId != postId)
            {
                return false;
            }

            // Cập nhật ảnh
            image.ImageUrl = imageDto.ImageUrl;
            await _postRepository.UpdatePostImageAsync(image);
            await _postRepository.SaveChangesAsync();

            return true;
        }

        public async Task<bool> DeletePostImageAsync(int imageId, string userId)
        {
            // Kiểm tra ảnh tồn tại
            var image = await _postRepository.GetPostImageByIdAsync(imageId);
            if (image == null)
            {
                return false;
            }

            // Kiểm tra post tồn tại và quyền
            var post = await _postRepository.GetByIdAsync(image.PostId);
            if (post == null)
            {
                return false;
            }

            // Kiểm tra quyền xóa ảnh
            if (post.AuthorId != userId && !await IsUserAdminOrManagerAsync(userId))
            {
                throw new UnauthorizedAccessException("You don't have permission to delete this post's images.");
            }

            // Kiểm tra xem có phải ảnh mặc định không
            if (image.IsDefault)
            {
                // Không cho phép xóa ảnh mặc định
                return false;
            }

            // Kiểm tra số lượng ảnh còn lại
            var images = await _postRepository.GetPostImagesAsync(image.PostId);
            if (images.Count <= 1)
            {
                // Không cho phép xóa ảnh cuối cùng
                return false;
            }

            // Xóa ảnh
            await _postRepository.DeletePostImageAsync(image);
            await _postRepository.SaveChangesAsync();

            return true;
        }

        public async Task<bool> SetDefaultImageAsync(int postId, int imageId, string userId)
        {
            // Kiểm tra post tồn tại và quyền
            var post = await _postRepository.GetByIdAsync(postId);
            if (post == null)
            {
                return false;
            }

            // Kiểm tra quyền sửa bài viết
            if (post.AuthorId != userId && !await IsUserAdminOrManagerAsync(userId))
            {
                throw new UnauthorizedAccessException("You don't have permission to update this post's images.");
            }

            // Kiểm tra ảnh tồn tại
            var image = await _postRepository.GetPostImageByIdAsync(imageId);
            if (image == null || image.PostId != postId)
            {
                return false;
            }

            // Đặt ảnh mặc định
            await _postRepository.SetDefaultImageAsync(postId, imageId);
            await _postRepository.SaveChangesAsync();

            return true;
        }

        public async Task<List<PostDTO>> GetAllPostsForODataAsync()
        {
            // Lấy tất cả posts với related data để OData có thể filter
            var posts = await _postRepository.GetAllPostsWithDetailsAsync();
            return _mapper.Map<List<PostDTO>>(posts);
        }

        public IQueryable<PostDTO> GetAllPostsQueryable()
        {
            // Lấy IQueryable trực tiếp để OData filter trên database, chỉ lấy post đã publish
            var postsQuery = _postRepository.GetAllPostsQueryable().Where(p => p.IsPublished == true);
            // Map sang DTO và return IQueryable
            return postsQuery.Select(p => new PostDTO
            {
                PostId = p.PostId,
                AuthorId = p.AuthorId,
                AuthorName = p.Author.UserName ?? "",
                CategoryId = p.CategoryId,
                CategoryName = p.Category.Name,
                Title = p.Title,
                Content = p.Content,
                CreatedAt = p.CreatedAt,
                UpdatedAt = p.UpdatedAt,
                IsPublished = p.IsPublished,
                Tags = p.PostTags.Select(pt => new DTOs.TagDTO
                {
                    TagId = pt.Tag.TagId,
                    Name = pt.Tag.Name
                }).ToList(),
                Images = p.Images.Select(img => new DTOs.PostImageDTO
                {
                    PostImageId = img.PostImageId,
                    PostId = img.PostId,
                    ImageUrl = img.ImageUrl,
                    IsDefault = img.IsDefault
                }).ToList(),
                LikesCount = p.Likes.Count,
                CommentsCount = p.Comments.Count
            });
        }

        private async Task<bool> IsUserAdminOrManagerAsync(string userId)
        {
            var user = await _userManager.FindByIdAsync(userId);
            if (user == null)
            {
                return false;
            }

            return await _userManager.IsInRoleAsync(user, "Admin") || 
                   await _userManager.IsInRoleAsync(user, "Manager");
        }
    }
} 