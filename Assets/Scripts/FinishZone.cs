using UnityEngine;
using TMPro;

public class FinishZone : MonoBehaviour
{
    [SerializeField] private GameObject finishPanel;
    [SerializeField] private TMP_Text finishTimeText;
    [SerializeField] private MonoBehaviour playerController;

    private bool finished = false;

    private void OnTriggerEnter(Collider other)
    {
        if (finished) return;
        if (!other.CompareTag("Player")) return;

        finished = true;

        Time.timeScale = 0f;

        if (playerController != null)
            playerController.enabled = false;

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        if (finishPanel != null)
            finishPanel.SetActive(true);

        float t = Time.timeSinceLevelLoad;
        if (finishTimeText != null)
            finishTimeText.text = $"Время: {t:F2} с";

        Debug.Log($"Finish: {t:F2}");
    }
}