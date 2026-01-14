namespace Spacecrafts;

public abstract class MobileVessel: Spacecraft
{
    protected float Velocity;
    private List<SpaceStation> _availableStations;

    public void Dock(SpaceStation station)
    {
    }

    public MobileVessel(int reg, int year, string name) : base(reg, year, name)
    {
        
    }

    protected int VelocityAdjustment()
    {
        if (_year < 2150)
        {
            return -30;
        }
        else if (_year > 2200)
        {
            return 15;
        }
        return 0;

    }

    public override string ToString()
    {
        return base.ToString() + $"-{Velocity}";
    }
}