
public class Stat
{
    float statValue;

    string name;
    public Stat(float Stat)
    {
        statValue = Stat;
    }
    
    public string Name { get => name; set => name = value; }
    public float Value { get => statValue; set => statValue = value; }
}
