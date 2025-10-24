using EquipmentRentalApp.Models;

namespace EquipmentRentalApp.Services;

public interface ICachedDataService
{
    IEnumerable<Client> GetClients(int count = 20);
    IEnumerable<Damage> GetDamages(int count = 20);
    IEnumerable<Equipment> GetEquipment(int count = 20);
    IEnumerable<EquipmentType> GetEquipmentTypes(int count = 20);
    IEnumerable<MaintenanceSchedule> GetMaintenanceSchedules(int count = 20);
    IEnumerable<RentalContract> GetRentalContracts(int count = 20);
    void EnsureCached();
}