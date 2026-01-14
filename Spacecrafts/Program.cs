// See https://aka.ms/new-console-template for more information

using Spacecrafts;

Starfleet starfleet = new Starfleet();
starfleet.Generate();
foreach (var spacecraft in starfleet.ListSpacecrafts())
{
    Console.WriteLine(spacecraft);
}

Console.WriteLine(((CargoShip) starfleet.ListSpacecrafts()[1]).Announce());

Console.WriteLine(((DiscoveryShip) starfleet.ListSpacecrafts()[2]).Log((SpaceStation) starfleet.ListSpacecrafts()[0]));
