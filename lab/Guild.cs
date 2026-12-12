public class Guild
{
    public string Name { get; private set; }
    private readonly List<Hero> _members = new List<Hero>();

    public int MemberCount => _members.Count;

    public Guild(string name)
    {
        Name = string.IsNullOrWhiteSpace(name) ? "Гильдия" : name.Trim();
    }

    public void AddHero(Hero hero)
    {
        _members.Add(hero);
    }

    public Hero? FindHeroByName(string name)
    {
        string cleanName = name.Trim().ToLower();
        foreach (Hero hero in _members)
        {
            if (hero.Name.ToLower() == cleanName)
            {
                return hero;
            }
        }
        return null;
    }
}