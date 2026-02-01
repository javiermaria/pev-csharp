using System;
using CSharpExercises;
using UnityEngine;

public class ExerciseTestRunnerComponent : MonoBehaviour
{
    // Start is called before the first frame update
    void Start()
    {
        ExerciseTestRunner testRunner = new ExerciseTestRunner();
        testRunner.Run();
    }
}
