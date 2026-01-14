namespace Spacecrafts;

public class Starfleet
{
    private List<Spacecraft> _spacecrafts;

    public void Generate()
    {
        _spacecrafts = new List<Spacecraft>();
        _spacecrafts.Add(new SpaceStation(1, 2140, "Station_1"));
        _spacecrafts.Add(new CargoShip(2, 2250, "Cargo_1"));
        _spacecrafts.Add(new DiscoveryShip(3, 2000, "Scout_1"));
    }

    public List<Spacecraft> ListSpacecrafts()
    {
        return new List<Spacecraft>(_spacecrafts);
    }
    
}