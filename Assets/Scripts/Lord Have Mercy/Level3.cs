using System.Threading.Tasks;

public class Level3 : Level1
{
    protected override void Start()
    {
        base.Start();
        goal = 15;
        timeBetween = 1f;
        methods.Add(upDownAndDownUp);
        methods.Add(leftRightAndRightLeft);
    }

    protected async Task upDownAndDownUp()
    {
        await Task.WhenAll(rowsInSeriesUpDown(), rowsInSeriesDownUp());
    }

    protected async Task leftRightAndRightLeft()
    {
        await Task.WhenAll(rowsInSeriesLeftRight(), rowsInSeriesRightLeft());
    }

}