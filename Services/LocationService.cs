using CarRentalSystem.Data;
using CarRentalSystem.Data.Repositories;
using CarRentalSystem.Models;

namespace CarRentalSystem.Services;

public class LocationService
{
    private readonly LocationsRepository _repo = new();

    public List<Location> GetAll() => _repo.GetAll();

    public void Create(Location l)
    {
        if (string.IsNullOrWhiteSpace(l.Name))
            throw new ArgumentException("Naziv lokacije je obvezan.");

        _repo.Add(l);
    }

    public void Update(Location l)
    {
        if (l.Id <= 0) throw new ArgumentException("Neispravan ID.");
        _repo.Update(l);
    }

    public void Delete(int id)
    {
        if (id <= 0) throw new ArgumentException("Neispravan ID.");
        _repo.Delete(id);
    }
}
