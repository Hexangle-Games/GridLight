using System.Threading.Tasks;

public class Level2 : Level1
{
    protected override void Start()
    {
        base.Start();
        goal = 15;
        timeBetween = 1.8f;
    }
}