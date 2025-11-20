using Microsoft.Extensions.Caching.Memory;
using System;
using System.Collections.Generic;
using System.Text;

namespace PIA_Model.Services.ThemeService
{
    public class MyPrefferedTheme : IMyPrefferedTheme
    {
        private IMemoryCache _cache;

        public MyPrefferedTheme(IMemoryCache memoryCache)
        {
            _cache = memoryCache;
        }

        public string GetPreferedTheme()
        {
            // Look for cache key.
            if (!_cache.TryGetValue("MyPreferedTheme", out string result))
            {
                // Key not in cache, so get data.
                //result = (await _context.Environment_Variable.FirstOrDefaultAsync(x => x.Name == "Restaurant_Web_Address")).Value;
                result = "white";

                // Set cache options.
                var cacheEntryOptions = new MemoryCacheEntryOptions()
                    // Keep in cache for this time, reset time if accessed.
                    .SetSlidingExpiration(TimeSpan.FromDays(7));

                // Save data in cache.
                _cache.Set("MyPreferedTheme", result, cacheEntryOptions);
                return result;
            }
            result = _cache.Get("MyPreferedTheme") as string;
            return result;
        }

        //public string GetPreferedTheme()
        //{
        //    // Look for cache key.
        //    if (!_cache.TryGetValue("MyPreferedTheme", out string result))
        //    {
        //        // Key not in cache, so get data.
        //        //result = (await _context.Environment_Variable.FirstOrDefaultAsync(x => x.Name == "Restaurant_Web_Address")).Value;
        //        result = (new Random().Next(300) == 21) ? "dark" : "white";

        //        // Set cache options.
        //        var cacheEntryOptions = new MemoryCacheEntryOptions()
        //            // Keep in cache for this time, reset time if accessed.
        //            .SetSlidingExpiration(TimeSpan.FromHours(3));

        //        // Save data in cache.
        //        _cache.Set("MyPreferedTheme", result, cacheEntryOptions);
        //        return result;
        //    }
        //    result = _cache.Get("MyPreferedTheme") as string;
        //    return result;
        //}
    }
}
