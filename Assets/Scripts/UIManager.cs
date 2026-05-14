using UnityEngine;
using UnityEngine.UIElements;
using UnityEngine.SceneManagement;

public class UIManager : MonoBehaviour
{
    private VisualElement root, loginScreen, hud, mainMenu, recordsScreen;
    private Label timerLabel, collisionLabel, recordsList, finishLabel;
    private TextField loginInput;

    void OnEnable() {
        root = GetComponent<UIDocument>().rootVisualElement;

        loginScreen = root.Q<VisualElement>("LoginScreen");
        hud = root.Q<VisualElement>("HUD");
        mainMenu = root.Q<VisualElement>("MainMenu");
        recordsScreen = root.Q<VisualElement>("RecordsScreen");

        loginInput = root.Q<TextField>("LoginInput");
        timerLabel = root.Q<Label>("TimerLabel");
        collisionLabel = root.Q<Label>("CollisionLabel");
        recordsList = root.Q<Label>("RecordsList");
        finishLabel = root.Q<Label>("FinishLabel");

        root.Q<Button>("StartBtn").clicked += () => {
            GameManager.Instance.currentPlayerName = loginInput.value;
            SwitchTo(hud);
            GameManager.Instance.isPlaying = true;
            Time.timeScale = 1;
        };

        root.Q<Button>("RestartBtn").clicked += () => SceneManager.LoadScene(0);
        root.Q<Button>("ExitBtn").clicked += Application.Quit;
        root.Q<Button>("RecordsBtn").clicked += ShowRecords;
        root.Q<Button>("BackBtn").clicked += () => SwitchTo(mainMenu);

        Time.timeScale = 0; 
        SwitchTo(loginScreen);
    }

    void Update() {
        if (GameManager.Instance.isPlaying) {
            timerLabel.text = $"Час: {GameManager.Instance.timer:F1}";
            collisionLabel.text = $"Зіткнення: {GameManager.Instance.collisions}";
        }
        if (Input.GetKeyDown(KeyCode.Escape)) SwitchTo(mainMenu);
    }

    public void FinishLevel() { 
        GameManager.Instance.isPlaying = false;
        finishLabel.style.display = DisplayStyle.Flex;
        GameManager.Instance.SaveScore();
        Invoke("ShowRecords", 2f);
    }

   void ShowRecords() {
    SwitchTo(recordsScreen);
    recordsList.text = "ТАБЛИЦЯ РЕКОРДІВ \n\n";
        foreach (var record in GameManager.Instance.records) {
        recordsList.text += $"{record.name}: {record.time:F1}с (Зіткнень: {record.hits})\n";
    }
}

    void SwitchTo(VisualElement panel) {
        loginScreen.style.display = (panel == loginScreen) ? DisplayStyle.Flex : DisplayStyle.None;
        hud.style.display = (panel == hud) ? DisplayStyle.Flex : DisplayStyle.None;
        mainMenu.style.display = (panel == mainMenu) ? DisplayStyle.Flex : DisplayStyle.None;
        recordsScreen.style.display = (panel == recordsScreen) ? DisplayStyle.Flex : DisplayStyle.None;
    }
}