
using System.Text.Json;
using MediaUploadApp.Data.Data;
using MediaUploadApp.Data.Models.Auth;
using MediaUploadApp.Services.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Distributed;

namespace MediaUploadApp.Services.Repositories
{
    public class UserService : IUserService
    {
        public readonly IDistributedCache _cache;
        public readonly MediaFileDbContext _mediaFileDbContext;
        public UserService(IDistributedCache cache, MediaFileDbContext mediaFileDbContext)
        {
            _cache = cache;
            _mediaFileDbContext = mediaFileDbContext;
        }
        public async Task<IEnumerable<User>> GetAllUserAsync() //If found, deserialize and return the cached list (no DB hit).
        {
            var cacheKey = "all_users"; // Defines a unique key for storing/retrieving cached data in Redis.
            var cacheData = await _cache.GetStringAsync(cacheKey); // Tries to get the user list from Redis cache.

            if (cacheData != null)
                return JsonSerializer.Deserialize<List<User>>(cacheData)!; //If found, deserialize and return the cached list (no DB hit).\

            var users = await _mediaFileDbContext.Users.ToListAsync(); //If not found in cache, fetch users from the database.

            //Store the fresh data in Redis for 5 minutes.
            await _cache.SetStringAsync(cacheKey, JsonSerializer.Serialize(users), new DistributedCacheEntryOptions
            {
                AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(5)
            });
            return users;
        }
    }
}