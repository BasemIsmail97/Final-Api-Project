using Domain.Contracts;
using Services.Abstraction.Contracts;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Services.Implementations
{
    public class CacheService(ICacheRepository _cacheRepository) : ICacheService
    {
        public async Task<string?> GetCacheValueAsync(string key)
        => await _cacheRepository.GetAsync(key);

        public async Task SetCacheValueAsync(string key, object value, TimeSpan duration)
        => await _cacheRepository.SetAsync(key, value, duration);
    }
}
