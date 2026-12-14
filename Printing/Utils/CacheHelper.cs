using System.Runtime.Caching;

namespace SteelsCAM.Printing.Utils;

// Enterprise Library 4.1 Caching (CacheManager, "Null Storage", süresiz) yerine System.Runtime.Caching.MemoryCache.
// Davranış: anahtar/değer önbelleği, süresiz kayıt; olmayan anahtar için null; Flush tümünü siler.
public class CacheHelper
{
	private MemoryCache _cache = new MemoryCache("PrintEngine.CacheHelper");

	public int Count => (int)_cache.GetCount();

	public object this[string key] => _cache.Get(key);

	public void Add(string key, object data)
	{
		// EntLib: aynı anahtarı yeniden eklemek eskisinin yerini alır; null veri MemoryCache'te tutulamaz -> kaydı sil
		if (data == null)
		{
			_cache.Remove(key);
			return;
		}
		_cache.Set(key, data, ObjectCache.InfiniteAbsoluteExpiration);
	}

	public bool Contains(string key)
	{
		return _cache.Contains(key);
	}

	public void Flush()
	{
		MemoryCache old = _cache;
		_cache = new MemoryCache("PrintEngine.CacheHelper");
		old.Dispose();
	}

	public object GetData(string key)
	{
		return _cache.Get(key);
	}

	public void Remove(string key)
	{
		_cache.Remove(key);
	}
}
