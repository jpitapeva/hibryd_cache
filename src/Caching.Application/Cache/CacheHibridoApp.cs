using AutoMapper;
using Caching.Application.Interfaces;
using Caching.Domain.Entities;
using Caching.Domain.Interfaces.Service;
using Caching.Model.ViewModel;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace Caching.Application.Cache
{
    public class CacheHibridoApp : ICacheHibridoApp
    {
        private readonly ICacheHibridoService _CacheService;
        private readonly IMapper _mapper;

        public CacheHibridoApp(IMapper mapper, ICacheHibridoService CacheService)
        {
            _mapper = mapper;
            _CacheService = CacheService;
        }

        public Task InserirAsync(ValorViewModel.Request request, int tempoExpiracaoCacheEmMinutos, CancellationToken cancelationToken)
        {
            var entities = _mapper.Map<Entities>(request);
            return _CacheService.InsereValorServiceAsync(entities, tempoExpiracaoCacheEmMinutos, cancelationToken);
        }

        public async Task<ValorViewModel.Response> ObterOuInserirValorAsync(Guid valorId, int tempoExpiracaoCacheEmMinutos, CancellationToken cancelationToken)
        {
            var result = await _CacheService.ObterValorServiceAsync(valorId, tempoExpiracaoCacheEmMinutos, cancelationToken);
            return _mapper.Map<ValorViewModel.Response>(result);
        }

        public Task RemoverAsync(RemoveCacheViewModel.Request request, CancellationToken cancelationToken)
        {
            return _CacheService.RemoverAsync(request.Chave, cancelationToken);
        }
    }
}