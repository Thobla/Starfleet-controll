using Microsoft.VisualBasic;

namespace Spacecrafts;

public class DiscoveryShip: MobileVessel
{
    public string Log(SpaceStation station)
    {
        return $"{DateTime.Now}-{station.GetReg()}";
    }

    public DiscoveryShip(int reg, int year, string name) : base(reg, year, name)
    {
        Velocity = 450 + VelocityAdjustment();
    }
}