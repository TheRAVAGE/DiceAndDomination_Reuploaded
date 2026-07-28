using UnityEngine;

public class FPSManager : MonoBehaviour
{
    [SerializeField] private int frameTarget = 60;

    private void Start()
    {
        Application.targetFrameRate = frameTarget;
    }
}
