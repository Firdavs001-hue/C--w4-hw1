namespace task2;

public abstract class Animal
{
    private string _name = string.Empty;
    
    public void SetName(string name)
    {
        _name = name;
    }

    public string GetName()
    {
        return _name;
    }

    public abstract void Eat();
}
