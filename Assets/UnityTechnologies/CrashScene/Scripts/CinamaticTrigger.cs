using UnityEngine;

public class CinamaticTrigger : MonoBehaviour
{
    [SerializeField] GameObject cinamaticCamera;
    [SerializeField] GameObject cutscene;
    [SerializeField] GameObject fpsController;
    private void OnTriggerEnter(Collider other)
    {
        // Debug.Log("Trigger");
        if (!other.CompareTag("Player")) return;

    fpsController.SetActive(false);
    cinamaticCamera.SetActive(true);
    cutscene.SetActive(true);
    }
}
