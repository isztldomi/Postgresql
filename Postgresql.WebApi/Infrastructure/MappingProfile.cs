using AutoMapper;
using System.Diagnostics.Eventing.Reader;
using Postgresql.DataAccess.Models;
using Postgresql.Shared.Models;

namespace Postgresql.WebApi.Infrastructure
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            CreateMap<Book, BookResponseDto>();
            CreateMap<BookRequestDto, Book>();
        }
    }
}
