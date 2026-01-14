namespace Spacecrafts;

public abstract class Spacecraft
{
    protected int _reg;
    protected int _year;
    protected string _name;


    public Spacecraft(int reg, int year, string name)
    {
        _reg = reg;
        _year = year;
        _name = name;
    }

    public override string ToString()
    {
        return $"{_reg}-{_year}-{_name}";
    }
}