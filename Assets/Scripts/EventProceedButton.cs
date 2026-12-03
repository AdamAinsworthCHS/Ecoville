using UnityEngine;
using UnityEngine.UI;

public class EventProceedButton : MonoBehaviour
{
    private GameObject eventContainer;
    private Button button;
    private GameController gameController;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        button = this.GetComponent<Button>();
        button.onClick.AddListener(TaskOnClick);
        eventContainer = GameObject.Find("EventContainer");
        gameController = GameObject.Find("GameController").GetComponent<GameController>();

        eventContainer.GetComponent<CanvasGroup>().alpha = 0;
        eventContainer.GetComponent<CanvasGroup>().interactable = false;
        eventContainer.GetComponent<CanvasGroup>().blocksRaycasts = false;
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    void TaskOnClick()
    {
        eventContainer.GetComponent<CanvasGroup>().alpha = 0;
        eventContainer.GetComponent<CanvasGroup>().interactable = false;
        eventContainer.GetComponent<CanvasGroup>().blocksRaycasts = false;
        gameController.uiPause = false;
    }
}
