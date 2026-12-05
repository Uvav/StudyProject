using UnityEngine;

public class FinishZone : MonoBehaviour
{
    private bool _isFinished = false;
    private float _finishTime = 0f;

    void OnTriggerEnter(Collider other)
    {
        
        if (other.GetComponent<Collector>() != null && !_isFinished)
        {
            _isFinished = true;
            _finishTime = Time.timeSinceLevelLoad; 


            Debug.Log($"Финиш! Время прохождения: {_finishTime:F2} секунд.");

            other.GetComponent<PlayerMove>().enabled = false;
        }
    }

    void OnGUI()
    {
        if (_isFinished)
        {
            GUIStyle style = new GUIStyle();
            style.fontSize = 50;
            style.normal.textColor = Color.green; 
            style.fontStyle = FontStyle.Bold;
            style.alignment = TextAnchor.MiddleCenter; 


            GUI.Label(new Rect(Screen.width / 2 - 300, Screen.height / 2 - 50, 600, 100),
                      $"ФИНИШ!\nВремя: {_finishTime:F2} сек.", style);
        }
    }
}