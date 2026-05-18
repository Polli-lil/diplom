using AutoMapper;
using Domain.Models;
using WebAtlasApp.Controllers.CreatureDirectories.Models;

namespace WebAtlasApp.Controllers.CreatureDirectories.Mapping
{
    public class CreatureDirectoryProfile : Profile
    {
        public CreatureDirectoryProfile()
        {
            CreateMap<CreatureDirectory, CreatureDirectoryDTO>().ReverseMap();
        }
    }
}
