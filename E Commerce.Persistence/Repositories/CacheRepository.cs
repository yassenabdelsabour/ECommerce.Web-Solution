using E_Commerce.Domain.Contracts;
using Microsoft.EntityFrameworkCore.Storage;
using StackExchange.Redis;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using IDatabase = StackExchange.Redis.IDatabase;

namespace E_Commerce.Persistence.Repositories
{
    public class CacheRepository : ICacheRepository
    {
        private readonly IDatabase _database;
        public CacheRepository(IConnectionMultiplexer connection)
        {
            _database = connection.GetDatabase();
        }

        public async Task<string?> GetAsync(string Cachekey)
        {
            var Cachevalue = await _database.StringGetAsync(Cachekey);
            return Cachevalue.IsNullOrEmpty ? null : Cachevalue.ToString();
        }

        public async Task SetAsync(string Cachekey, string Cachevalue, TimeSpan TimeToLive)
        {
            await _database.StringSetAsync(Cachekey,Cachevalue, TimeToLive);
        }
    }
}
