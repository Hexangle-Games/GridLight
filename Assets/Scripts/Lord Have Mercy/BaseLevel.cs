using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine;
using Random = UnityEngine.Random;

public class BaseLevel : MonoBehaviour
{

    protected int goal;
    protected float timeBetween = 1.5f;
    protected readonly List<Func<Task>> methods = new();
    private bool running = false;

    protected virtual void Start()
    {
        goal = 0;
    }

    void Update()
    {
        if (!running) generateRedTiles();
        if (Score.getScore() >= goal) {} // Make level win screen
    }

    private async void generateRedTiles()
    {
        running = true;
        await Awaitable.WaitForSecondsAsync(timeBetween);
        await methods[Random.Range(0, methods.Count)].Invoke();
        running = false;
    }
}