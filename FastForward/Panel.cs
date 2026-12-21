namespace FastForward;

class Panel
{
    public string Name { get; }

    public Panel(string name)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(name);
        Name = name;
    }
}
