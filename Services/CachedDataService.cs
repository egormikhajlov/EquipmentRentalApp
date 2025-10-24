using Microsoft.Extensions.Caching.Memory;
using EquipmentRentalApp.Models;

namespace EquipmentRentalApp.Services;

public class CachedDataService : ICachedDataService
{
    private readonly Db30528Context _db;
    private readonly IMemoryCache _cache;
    private readonly TimeSpan _cacheDuration = TimeSpan.FromSeconds(2 * 10 + 240); // N=10 → 260 сек

    public CachedDataService(Db30528Context db, IMemoryCache cache)
    {
        _db = db;
        _cache = cache;
    }

    public void EnsureCached()
    {
        GetClients();
        GetDamages();
        GetEquipment();
        GetEquipmentTypes();
        GetMaintenanceSchedules();
        GetRentalContracts();
    }

    public IEnumerable<Client> GetClients(int count = 20) =>
        _cache.GetOrCreate("Clients", e =>
        {
            e.AbsoluteExpirationRelativeToNow = _cacheDuration;
            return _db.Clients.Take(count).ToList();
        })!;

    public IEnumerable<Damage> GetDamages(int count = 20) =>
        _cache.GetOrCreate("Damages", e =>
        {
            e.AbsoluteExpirationRelativeToNow = _cacheDuration;
            return _db.Damages.Skip(4).Take(count).ToList();
        })!;

    public IEnumerable<Equipment> GetEquipment(int count = 20) =>
        _cache.GetOrCreate("Equipment", e =>
        {
            e.AbsoluteExpirationRelativeToNow = _cacheDuration;
            return _db.Equipment.Take(count).ToList();
        })!;

    public IEnumerable<EquipmentType> GetEquipmentTypes(int count = 20) =>
        _cache.GetOrCreate("EquipmentTypes", e =>
        {
            e.AbsoluteExpirationRelativeToNow = _cacheDuration;
            return _db.EquipmentTypes.Take(count).ToList();
        })!;

    public IEnumerable<MaintenanceSchedule> GetMaintenanceSchedules(int count = 20) =>
        _cache.GetOrCreate("MaintenanceSchedules", e =>
        {
            e.AbsoluteExpirationRelativeToNow = _cacheDuration;
            return _db.MaintenanceSchedules.Take(count).ToList();
        })!;

    public IEnumerable<RentalContract> GetRentalContracts(int count = 20) =>
        _cache.GetOrCreate("RentalContracts", e =>
        {
            e.AbsoluteExpirationRelativeToNow = _cacheDuration;
            return _db.RentalContracts.Take(count).ToList();
        })!;
}