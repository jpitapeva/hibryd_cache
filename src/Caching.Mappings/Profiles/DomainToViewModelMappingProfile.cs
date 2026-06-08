using AutoMapper;
using Caching.Domain.Entities;
using Caching.Model.ViewModel;

namespace Caching.Mappings.Profiles
{
    public class DomainToViewModelMappingProfile : Profile
    {
        public DomainToViewModelMappingProfile()
        {
            CreateMap<Entities, ValorViewModel.Response>();
        }
    }
}