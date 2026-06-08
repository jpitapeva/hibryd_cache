using AutoMapper;
using Caching.Application.Interfaces;
using Caching.Domain.Interfaces.Service;
using Caching.Model.ViewModel;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace Caching.Application.Cache
{
    public class RedisApp : IRedisApp
    {
        private readonly IMapper _mapper;
        private readonly ICacheRedisService _CacheRedisService;

        public RedisApp(IMapper mapper, ICacheRedisService CacheRedisService)
        {
            _mapper = mapper;
            _CacheRedisService = CacheRedisService;
        }

        public async Task<ValorViewModel.Response> ObterOuInserirValorAsync(Guid id, int tempoExpiracaoCacheEmMinutos, CancellationToken cancelationToken)
        {
            var cacheResponse = await _CacheRedisService.ObterValorServiceAsync(id, tempoExpiracaoCacheEmMinutos, cancelationToken);
            return _mapper.Map<ValorViewModel.Response>(cacheResponse);
        }

        public async Task RemoverAsync(RemoveCacheViewModel.Request request, CancellationToken cancelationToken)
        {
            await _CacheRedisService.RemoverAsync(request.Chave, cancelationToken);
        }
    }
}