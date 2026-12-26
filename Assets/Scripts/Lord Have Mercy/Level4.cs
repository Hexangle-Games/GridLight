using System.Threading.Tasks;

public class Level4 : Level3
{
    protected override void Start()
    {
        base.Start();
        goal = 20;
        timeBetween = 1.5f;
    }
}