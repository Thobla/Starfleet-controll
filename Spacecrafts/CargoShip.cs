namespace Spacecrafts;

public class CargoShip: MobileVessel
{
    private static Random random = new Random();
    private int _food;
    private int _medicine;
    private int _weapons;

    public string Announce()
    {
        return $"Registration: {_reg}-Food: {_food}-Medicine: {_medicine}-Weapons: {_weapons}";
    }

    public CargoShip(int reg, int year, string name) : base(reg, year, name)
    {
        _food = random.Next(0, 5);
        _medicine = random.Next(0, 5);
        _weapons = random.Next(0, 5);

        Velocity = 150 + VelocityAdjustment();
    }
}