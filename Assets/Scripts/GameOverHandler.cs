using UnityEngine;

public class GameOverHandler : MonoBehaviour {
    void Start() {
        if (GameManager.Instance != null)
            GameManager.Instance.OnLose += HandleGameOver; 
    }

    void HandleGameOver() {
        Debug.Log("<b>[Handler]</b> Отримано сигнал про програш! Виводжу лог у консоль.");
    }
}