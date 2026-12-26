using System.Threading.Tasks;
using UnityEngine;

public class Level5 : Level4 {

    override protected void Start()
    {
        base.Start();
        goal = 25;
        timeBetween = 1.5f;
    }
    
}