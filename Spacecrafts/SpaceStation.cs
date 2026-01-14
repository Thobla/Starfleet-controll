namespace Spacecrafts;

public class SpaceStation: Spacecraft
{
    private List<MobileVessel> _dock;
    
    public void Dock(MobileVessel vessel){}

    public SpaceStation(int reg, int year, string name) : base(reg, year, name)
    {
        _dock = new List<MobileVessel>();
    }

    public int GetReg()
    {
        return _reg;
    }
}