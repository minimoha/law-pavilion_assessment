using AutoMapper;
using LMS.Domain.DTOs;
using LMS.Domain.Entities;

namespace LMS.Service.Mapping;

public class BookMappingProfile : Profile
{
    public BookMappingProfile()
    {
        CreateMap<CreateBookDto, Book>();
        CreateMap<UpdateBookDto, Book>();
        CreateMap<Book, BookDto>();
    }
}
