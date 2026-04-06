using UnityEngine;

[CreateAssetMenu(fileName = "SimpleRandomWalkParam_", menuName ="PCG/SimpleRandomWalkData")]
public class SimpleRandomWalkData : ScriptableObject
{
    public int iterations = 10, walkLength = 10;
    public bool startRandomlyEachIteration = true;
}
