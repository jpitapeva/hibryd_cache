using AutoMapper;
using Caching.Domain.Entities;
using Caching.Model.ViewModel;
using System.Diagnostics.CodeAnalysis;

namespace Caching.Mappings.Profiles
{
    [ExcludeFromCodeCoverage]
    public class ViewModelToDomainMappingProfile : Profile
    {
        public ViewModelToDomainMappingProfile()
        {
            CreateMap<ValorViewModel.Request, Entities>();
        }
    }
}