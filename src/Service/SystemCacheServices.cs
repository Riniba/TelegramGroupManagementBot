namespace TelegramGroupManagementBot;

public class SystemCacheServices
{
    private readonly ISqlSugarClient _db;
    private readonly IMemoryCache _cache;
    private static readonly TimeSpan DefaultCacheDuration = TimeSpan.FromMinutes(30);
    private const string BlackUsersCacheKeyPrefix = "BlackUsers:";
    private const string BlackKeyWordsCacheKeyPrefix = "BlackKeyWords:";
    private const string BlackFilesCacheKeyPrefix = "BlackFiles:";
    private const string BlackForwardChatsCacheKeyPrefix = "BlackForwardChats:";
    private const string BotSendMessagesCacheKeyPrefix = "BotSendMessages:";
    private const string ManagerConfigCacheKeyPrefix = "ManagerConfig:";
    private const string WhiteUsersCacheKeyPrefix = "WhiteUsers:";

    public SystemCacheServices(IMemoryCache cache, ISqlSugarClient db)
    {
        _cache = cache;
        _db = db;
    }

    private static string GetCacheKey(string prefix, long chatId)
        => $"{prefix}{chatId}";

    private void RemoveCache(string prefix, long chatId)
        => _cache.Remove(GetCacheKey(prefix, chatId));

    public async Task<ManagerConfig> AddManagerConfigAsync(ManagerConfig entity, TimeSpan? cacheDuration = null)
    {
        if (entity == null) throw new ArgumentNullException(nameof(entity));
        var saved = await _db.Insertable(entity).ExecuteReturnEntityAsync();
        var cacheKey = GetCacheKey(ManagerConfigCacheKeyPrefix, saved.ChatId);
        _cache.Set(cacheKey, saved, cacheDuration ?? DefaultCacheDuration);
        return saved;
    }

    public async Task<bool> UpdateManagerConfigAsync(ManagerConfig entity)
    {
        if (entity == null) throw new ArgumentNullException(nameof(entity));
        var rows = await _db.Updateable(entity).ExecuteCommandAsync();
        if (rows > 0)
        {
            var cacheKey = GetCacheKey(ManagerConfigCacheKeyPrefix, entity.ChatId);
            _cache.Set(cacheKey, entity, DefaultCacheDuration);
        }

        return rows > 0;
    }

    public async Task<bool> DeleteManagerConfigAsync(long chatId, int id)
    {
        var rows = await _db.Deleteable<ManagerConfig>().In(id).ExecuteCommandAsync();
        if (rows > 0)
        {
            RemoveCache(ManagerConfigCacheKeyPrefix, chatId);
        }

        return rows > 0;
    }

    public async Task<ManagerConfig> GetManagerConfigByChatIdAsync(long chatId, TimeSpan? cacheDuration = null)
    {
        var cacheKey = GetCacheKey(ManagerConfigCacheKeyPrefix, chatId);
        if (_cache.TryGetValue(cacheKey, out ManagerConfig cached))
        {
            return cached;
        }

        var entity = await _db.Queryable<ManagerConfig>()
            .Where(m => m.ChatId == chatId)
            .OrderBy(m => m.CreateTime, OrderByType.Desc)
            .FirstAsync();
        if (entity != null)
        {
            _cache.Set(cacheKey, entity, cacheDuration ?? DefaultCacheDuration);
        }

        return entity;
    }

    public async Task<WhiteUsers> AddWhiteUserAsync(WhiteUsers entity, TimeSpan? cacheDuration = null)
    {
        if (entity == null) throw new ArgumentNullException(nameof(entity));
        var saved = await _db.Insertable(entity).ExecuteReturnEntityAsync();
        var cacheKey = GetCacheKey(WhiteUsersCacheKeyPrefix, saved.ChatId);
        if (_cache.TryGetValue(cacheKey, out List<WhiteUsers> cachedList))
        {
            cachedList.Add(saved);
            cachedList = cachedList
                .OrderByDescending(m => m.CreateTime)
                .ToList();
            _cache.Set(cacheKey, cachedList, cacheDuration ?? DefaultCacheDuration);
        }
        else
        {
            _cache.Set(cacheKey, new List<WhiteUsers> { saved }, cacheDuration ?? DefaultCacheDuration);
        }

        return saved;
    }

    public async Task<bool> UpdateWhiteUserAsync(WhiteUsers entity)
    {
        if (entity == null) throw new ArgumentNullException(nameof(entity));
        var rows = await _db.Updateable(entity).ExecuteCommandAsync();
        if (rows > 0)
        {
            var cacheKey = GetCacheKey(WhiteUsersCacheKeyPrefix, entity.ChatId);
            if (_cache.TryGetValue(cacheKey, out List<WhiteUsers> cachedList))
            {
                var index = cachedList.FindIndex(m => m.Id == entity.Id);
                if (index >= 0)
                {
                    cachedList[index] = entity;
                    _cache.Set(cacheKey, cachedList, DefaultCacheDuration);
                }
            }
        }

        return rows > 0;
    }

    public async Task<bool> DeleteWhiteUserAsync(long chatId, int id)
    {
        var rows = await _db.Deleteable<WhiteUsers>().In(id).ExecuteCommandAsync();
        if (rows > 0)
        {
            var cacheKey = GetCacheKey(WhiteUsersCacheKeyPrefix, chatId);
            if (_cache.TryGetValue(cacheKey, out List<WhiteUsers> cachedList))
            {
                cachedList = cachedList.Where(m => m.Id != id).ToList();
                _cache.Set(cacheKey, cachedList, DefaultCacheDuration);
            }
        }

        return rows > 0;
    }

    public async Task<WhiteUsers> GetWhiteUserAsync(long chatId, int id, TimeSpan? cacheDuration = null)
    {
        var list = await GetWhiteUserListAsync(chatId, cacheDuration);
        return list.FirstOrDefault(m => m.Id == id);
    }

    public async Task<List<WhiteUsers>> GetWhiteUserListAsync(long chatId, TimeSpan? cacheDuration = null)
    {
        var cacheKey = GetCacheKey(WhiteUsersCacheKeyPrefix, chatId);
        if (_cache.TryGetValue(cacheKey, out List<WhiteUsers> cachedList))
        {
            return cachedList;
        }

        var list = await _db.Queryable<WhiteUsers>()
            .Where(m => m.ChatId == chatId)
            .OrderBy(m => m.CreateTime, OrderByType.Desc)
            .ToListAsync();
        _cache.Set(cacheKey, list, cacheDuration ?? DefaultCacheDuration);
        return list;
    }

    public async Task<BlackUsers> AddBlackUserAsync(BlackUsers entity, TimeSpan? cacheDuration = null)
    {
        if (entity == null) throw new ArgumentNullException(nameof(entity));
        var saved = await _db.Insertable(entity).ExecuteReturnEntityAsync();
        var cacheKey = GetCacheKey(BlackUsersCacheKeyPrefix, saved.ChatId);
        if (_cache.TryGetValue(cacheKey, out List<BlackUsers> cachedList))
        {
            cachedList.Add(saved);
            cachedList = cachedList
                .OrderByDescending(m => m.CreateTime)
                .ToList();
            _cache.Set(cacheKey, cachedList, cacheDuration ?? DefaultCacheDuration);
        }
        else
        {
            _cache.Set(cacheKey, new List<BlackUsers> { saved }, cacheDuration ?? DefaultCacheDuration);
        }

        return saved;
    }

    public async Task<bool> UpdateBlackUserAsync(BlackUsers entity)
    {
        if (entity == null) throw new ArgumentNullException(nameof(entity));
        var rows = await _db.Updateable(entity).ExecuteCommandAsync();
        if (rows > 0)
        {
            var cacheKey = GetCacheKey(BlackUsersCacheKeyPrefix, entity.ChatId);
            if (_cache.TryGetValue(cacheKey, out List<BlackUsers> cachedList))
            {
                var index = cachedList.FindIndex(m => m.Id == entity.Id);
                if (index >= 0)
                {
                    cachedList[index] = entity;
                    _cache.Set(cacheKey, cachedList, DefaultCacheDuration);
                }
            }
        }

        return rows > 0;
    }

    public async Task<bool> DeleteBlackUserAsync(long chatId, int id)
    {
        var rows = await _db.Deleteable<BlackUsers>().In(id).ExecuteCommandAsync();
        if (rows > 0)
        {
            var cacheKey = GetCacheKey(BlackUsersCacheKeyPrefix, chatId);
            if (_cache.TryGetValue(cacheKey, out List<BlackUsers> cachedList))
            {
                cachedList = cachedList.Where(m => m.Id != id).ToList();
                _cache.Set(cacheKey, cachedList, DefaultCacheDuration);
            }
        }

        return rows > 0;
    }

    public async Task<BlackUsers> GetBlackUserAsync(long chatId, int id, TimeSpan? cacheDuration = null)
    {
        var list = await GetBlackUserListAsync(chatId, cacheDuration);
        return list.FirstOrDefault(m => m.Id == id);
    }

    public async Task<List<BlackUsers>> GetBlackUserListAsync(long chatId, TimeSpan? cacheDuration = null)
    {
        var cacheKey = GetCacheKey(BlackUsersCacheKeyPrefix, chatId);
        if (_cache.TryGetValue(cacheKey, out List<BlackUsers> cachedList))
        {
            return cachedList;
        }

        var list = await _db.Queryable<BlackUsers>()
            .Where(m => m.ChatId == chatId)
            .OrderBy(m => m.CreateTime, OrderByType.Desc)
            .ToListAsync();
        _cache.Set(cacheKey, list, cacheDuration ?? DefaultCacheDuration);
        return list;
    }

    public async Task<BlackKeyWords> AddBlackKeyWordAsync(BlackKeyWords entity, TimeSpan? cacheDuration = null)
    {
        if (entity == null) throw new ArgumentNullException(nameof(entity));
        var saved = await _db.Insertable(entity).ExecuteReturnEntityAsync();
        var cacheKey = GetCacheKey(BlackKeyWordsCacheKeyPrefix, saved.ChatId);
        if (_cache.TryGetValue(cacheKey, out List<BlackKeyWords> cachedList))
        {
            cachedList.Add(saved);
            cachedList = cachedList
                .OrderByDescending(m => m.CreateTime)
                .ToList();
            _cache.Set(cacheKey, cachedList, cacheDuration ?? DefaultCacheDuration);
        }
        else
        {
            _cache.Set(cacheKey, new List<BlackKeyWords> { saved }, cacheDuration ?? DefaultCacheDuration);
        }

        return saved;
    }

    public async Task<bool> UpdateBlackKeyWordAsync(BlackKeyWords entity)
    {
        if (entity == null) throw new ArgumentNullException(nameof(entity));
        var rows = await _db.Updateable(entity).ExecuteCommandAsync();
        if (rows > 0)
        {
            var cacheKey = GetCacheKey(BlackKeyWordsCacheKeyPrefix, entity.ChatId);
            if (_cache.TryGetValue(cacheKey, out List<BlackKeyWords> cachedList))
            {
                var index = cachedList.FindIndex(m => m.Id == entity.Id);
                if (index >= 0)
                {
                    cachedList[index] = entity;
                    _cache.Set(cacheKey, cachedList, DefaultCacheDuration);
                }
            }
        }

        return rows > 0;
    }

    public async Task<bool> DeleteBlackKeyWordAsync(long chatId, int id)
    {
        var rows = await _db.Deleteable<BlackKeyWords>().In(id).ExecuteCommandAsync();
        if (rows > 0)
        {
            var cacheKey = GetCacheKey(BlackKeyWordsCacheKeyPrefix, chatId);
            if (_cache.TryGetValue(cacheKey, out List<BlackKeyWords> cachedList))
            {
                cachedList = cachedList.Where(m => m.Id != id).ToList();
                _cache.Set(cacheKey, cachedList, DefaultCacheDuration);
            }
        }

        return rows > 0;
    }

    public async Task<BlackKeyWords> GetBlackKeyWordAsync(long chatId, int id, TimeSpan? cacheDuration = null)
    {
        var list = await GetBlackKeyWordListAsync(chatId, cacheDuration);
        return list.FirstOrDefault(m => m.Id == id);
    }

    public async Task<List<BlackKeyWords>> GetBlackKeyWordListAsync(long chatId, TimeSpan? cacheDuration = null)
    {
        var cacheKey = GetCacheKey(BlackKeyWordsCacheKeyPrefix, chatId);
        if (_cache.TryGetValue(cacheKey, out List<BlackKeyWords> cachedList))
        {
            return cachedList;
        }

        var list = await _db.Queryable<BlackKeyWords>()
            .Where(m => m.ChatId == chatId)
            .OrderBy(m => m.CreateTime, OrderByType.Desc)
            .ToListAsync();
        _cache.Set(cacheKey, list, cacheDuration ?? DefaultCacheDuration);
        return list;
    }

    public async Task<BlackFiles> AddBlackFileAsync(BlackFiles entity, TimeSpan? cacheDuration = null)
    {
        if (entity == null) throw new ArgumentNullException(nameof(entity));
        var saved = await _db.Insertable(entity).ExecuteReturnEntityAsync();
        var cacheKey = GetCacheKey(BlackFilesCacheKeyPrefix, saved.ChatId);
        if (_cache.TryGetValue(cacheKey, out List<BlackFiles> cachedList))
        {
            cachedList.Add(saved);
            cachedList = cachedList
                .OrderByDescending(m => m.CreateTime)
                .ToList();
            _cache.Set(cacheKey, cachedList, cacheDuration ?? DefaultCacheDuration);
        }
        else
        {
            _cache.Set(cacheKey, new List<BlackFiles> { saved }, cacheDuration ?? DefaultCacheDuration);
        }

        return saved;
    }

    public async Task<bool> UpdateBlackFileAsync(BlackFiles entity)
    {
        if (entity == null) throw new ArgumentNullException(nameof(entity));
        var rows = await _db.Updateable(entity).ExecuteCommandAsync();
        if (rows > 0)
        {
            var cacheKey = GetCacheKey(BlackFilesCacheKeyPrefix, entity.ChatId);
            if (_cache.TryGetValue(cacheKey, out List<BlackFiles> cachedList))
            {
                var index = cachedList.FindIndex(m => m.Id == entity.Id);
                if (index >= 0)
                {
                    cachedList[index] = entity;
                    _cache.Set(cacheKey, cachedList, DefaultCacheDuration);
                }
            }
        }

        return rows > 0;
    }

    public async Task<bool> DeleteBlackFileAsync(long chatId, int id)
    {
        var rows = await _db.Deleteable<BlackFiles>().In(id).ExecuteCommandAsync();
        if (rows > 0)
        {
            var cacheKey = GetCacheKey(BlackFilesCacheKeyPrefix, chatId);
            if (_cache.TryGetValue(cacheKey, out List<BlackFiles> cachedList))
            {
                cachedList = cachedList.Where(m => m.Id != id).ToList();
                _cache.Set(cacheKey, cachedList, DefaultCacheDuration);
            }
        }

        return rows > 0;
    }

    public async Task<BlackFiles> GetBlackFileAsync(long chatId, int id, TimeSpan? cacheDuration = null)
    {
        var list = await GetBlackFileListAsync(chatId, cacheDuration);
        return list.FirstOrDefault(m => m.Id == id);
    }

    public async Task<List<BlackFiles>> GetBlackFileListAsync(long chatId, TimeSpan? cacheDuration = null)
    {
        var cacheKey = GetCacheKey(BlackFilesCacheKeyPrefix, chatId);
        if (_cache.TryGetValue(cacheKey, out List<BlackFiles> cachedList))
        {
            return cachedList;
        }

        var list = await _db.Queryable<BlackFiles>()
            .Where(m => m.ChatId == chatId)
            .OrderBy(m => m.CreateTime, OrderByType.Desc)
            .ToListAsync();
        _cache.Set(cacheKey, list, cacheDuration ?? DefaultCacheDuration);
        return list;
    }

    public async Task<BlackForwardChats> AddBlackForwardChatAsync(BlackForwardChats entity, TimeSpan? cacheDuration = null)
    {
        if (entity == null) throw new ArgumentNullException(nameof(entity));
        var saved = await _db.Insertable(entity).ExecuteReturnEntityAsync();
        var cacheKey = GetCacheKey(BlackForwardChatsCacheKeyPrefix, saved.ChatId);
        if (_cache.TryGetValue(cacheKey, out List<BlackForwardChats> cachedList))
        {
            cachedList.Add(saved);
            cachedList = cachedList
                .OrderByDescending(m => m.CreateTime)
                .ToList();
            _cache.Set(cacheKey, cachedList, cacheDuration ?? DefaultCacheDuration);
        }
        else
        {
            _cache.Set(cacheKey, new List<BlackForwardChats> { saved }, cacheDuration ?? DefaultCacheDuration);
        }

        return saved;
    }

    public async Task<bool> UpdateBlackForwardChatAsync(BlackForwardChats entity)
    {
        if (entity == null) throw new ArgumentNullException(nameof(entity));
        var rows = await _db.Updateable(entity).ExecuteCommandAsync();
        if (rows > 0)
        {
            var cacheKey = GetCacheKey(BlackForwardChatsCacheKeyPrefix, entity.ChatId);
            if (_cache.TryGetValue(cacheKey, out List<BlackForwardChats> cachedList))
            {
                var index = cachedList.FindIndex(m => m.Id == entity.Id);
                if (index >= 0)
                {
                    cachedList[index] = entity;
                    _cache.Set(cacheKey, cachedList, DefaultCacheDuration);
                }
            }
        }

        return rows > 0;
    }

    public async Task<bool> DeleteBlackForwardChatAsync(long chatId, int id)
    {
        var rows = await _db.Deleteable<BlackForwardChats>().In(id).ExecuteCommandAsync();
        if (rows > 0)
        {
            var cacheKey = GetCacheKey(BlackForwardChatsCacheKeyPrefix, chatId);
            if (_cache.TryGetValue(cacheKey, out List<BlackForwardChats> cachedList))
            {
                cachedList = cachedList.Where(m => m.Id != id).ToList();
                _cache.Set(cacheKey, cachedList, DefaultCacheDuration);
            }
        }

        return rows > 0;
    }

    public async Task<BlackForwardChats> GetBlackForwardChatAsync(long chatId, int id, TimeSpan? cacheDuration = null)
    {
        var list = await GetBlackForwardChatListAsync(chatId, cacheDuration);
        return list.FirstOrDefault(m => m.Id == id);
    }

    public async Task<List<BlackForwardChats>> GetBlackForwardChatListAsync(long chatId, TimeSpan? cacheDuration = null)
    {
        var cacheKey = GetCacheKey(BlackForwardChatsCacheKeyPrefix, chatId);
        if (_cache.TryGetValue(cacheKey, out List<BlackForwardChats> cachedList))
        {
            return cachedList;
        }

        var list = await _db.Queryable<BlackForwardChats>()
            .Where(m => m.ChatId == chatId)
            .OrderBy(m => m.CreateTime, OrderByType.Desc)
            .ToListAsync();
        _cache.Set(cacheKey, list, cacheDuration ?? DefaultCacheDuration);
        return list;
    }

    public async Task<BotSendMessages> AddBotSendMessageAsync(BotSendMessages entity, TimeSpan? cacheDuration = null)
    {
        if (entity == null) throw new ArgumentNullException(nameof(entity));
        var saved = await _db.Insertable(entity).ExecuteReturnEntityAsync();
        if (saved.IsTemp)
        {
            _cache.Remove($"{BotSendMessagesCacheKeyPrefix}temp");
        }

        return saved;
    }

    public async Task<bool> UpdateBotSendMessageAsync(List<BotSendMessages> entities)
    {
        if (entities == null) throw new ArgumentNullException(nameof(entities));
        if (entities.Count == 0) return false;

        var rows = await _db.Updateable(entities).ExecuteCommandAsync();
        if (rows > 0)
        {
            _cache.Remove($"{BotSendMessagesCacheKeyPrefix}temp");
        }

        return rows > 0;
    }



    public async Task<List<BotSendMessages>> GetAllTempBotSendMessageListAsync(TimeSpan? cacheDuration = null)
    {
        var cacheKey = $"{BotSendMessagesCacheKeyPrefix}temp";
        if (_cache.TryGetValue(cacheKey, out List<BotSendMessages> cachedList))
        {
            return cachedList;
        }

        var threshold = DateTime.Now.AddSeconds(-30);
        var list = await _db.Queryable<BotSendMessages>()
            .Where(m => m.IsTemp && m.SendTime <= threshold)
            .OrderBy(m => m.SendTime, OrderByType.Desc)
            .ToListAsync();
        _cache.Set(cacheKey, list, cacheDuration ?? TimeSpan.FromSeconds(5));
        return list;
    }
}