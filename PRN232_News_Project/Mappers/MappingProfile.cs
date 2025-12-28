using AutoMapper;
using Microsoft.AspNetCore.Identity;
using PRN232_News_Project.DTOs;
using PRN232_News_Project.Models;

namespace PRN232_News_Project.Mappers
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            // Category mappings
            CreateMap<Category, CategoryDTO>();
            CreateMap<CategoryCreateDTO, Category>();
            CreateMap<CategoryUpdateDTO, Category>();

            // Tag mappings
            CreateMap<Tag, TagDTO>();
            CreateMap<TagCreateDTO, Tag>();
            CreateMap<TagUpdateDTO, Tag>();

            // Post mappings
            CreateMap<Post, PostDTO>()
                .ForMember(dest => dest.AuthorName, opt => opt.MapFrom(src => src.Author.UserName))
                .ForMember(dest => dest.CategoryName, opt => opt.MapFrom(src => src.Category.Name))
                .ForMember(dest => dest.Tags, opt => opt.MapFrom(src => src.PostTags.Select(pt => pt.Tag)))
                .ForMember(dest => dest.LikesCount, opt => opt.MapFrom(src => src.Likes.Count))
                .ForMember(dest => dest.CommentsCount, opt => opt.MapFrom(src => src.Comments.Count))
                .ForMember(dest => dest.DefaultImage, opt => opt.MapFrom(src => src.Images.FirstOrDefault(i => i.IsDefault)));

            CreateMap<PostCreateDTO, Post>()
                .ForMember(dest => dest.PostTags, opt => opt.Ignore())
                .ForMember(dest => dest.Images, opt => opt.Ignore())
                .ForMember(dest => dest.CreatedAt, opt => opt.MapFrom(_ => DateTime.Now));

            CreateMap<PostUpdateDTO, Post>()
                .ForMember(dest => dest.PostTags, opt => opt.Ignore())
                .ForMember(dest => dest.Images, opt => opt.Ignore())
                .ForMember(dest => dest.UpdatedAt, opt => opt.MapFrom(_ => DateTime.Now));

            // PostImage mappings
            CreateMap<PostImage, PostImageDTO>();
            CreateMap<PostImageCreateDTO, PostImage>()
                .ForMember(dest => dest.CreatedAt, opt => opt.MapFrom(_ => DateTime.Now));

            // Comment mappings
            CreateMap<Comment, CommentDTO>()
                .ForMember(dest => dest.AuthorName, opt => opt.MapFrom(src => src.Author.UserName))
                .ForMember(dest => dest.AuthorPicture, opt => opt.Ignore());

            CreateMap<CommentCreateDTO, Comment>()
                .ForMember(dest => dest.CreatedAt, opt => opt.MapFrom(_ => DateTime.Now));

            // PostLike mappings
            CreateMap<PostLike, PostLikeDTO>()
                .ForMember(dest => dest.UserName, opt => opt.MapFrom(src => src.User.UserName));
        }
    }
} 