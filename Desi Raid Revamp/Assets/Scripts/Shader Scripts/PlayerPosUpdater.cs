using UnityEngine;
using System.Collections;

public class PlayerPosUpdater : MonoBehaviour
{
    [SerializeField] private Transform PlayerObjectReference;
    [SerializeField] private Material OccludedMat;

    private static readonly int MaterialPlayerPosID = Shader.PropertyToID("_PlayerPos");
    
    private void Update()
    {
        OccludedMat.SetVector(MaterialPlayerPosID, PlayerObjectReference.position);
    }
}
