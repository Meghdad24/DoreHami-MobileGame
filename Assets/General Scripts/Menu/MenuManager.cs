using UnityEngine;

public class MenuManager : MonoBehaviour
{
    [Header("Panels")]
    [SerializeField] private GameObject mainMenuPanel;
    [SerializeField] private GameObject settingsPanel;
    [SerializeField] private GameObject onePlayePanel;
    [SerializeField] private GameObject twoPlayePanel;
    [SerializeField] private GameObject threePlayePanel;
    [SerializeField] private GameObject fourPlayePanel;
    [SerializeField] private GameObject _2VS2PlayePanel;

    private GameObject currentPanel;

    private void Start()
    {
        ShowMainMenu();
    }

    public void ShowMainMenu()
    {
        SwitchPanel(mainMenuPanel);
    }

    public void ShowSettings()
    {
        SwitchPanel(settingsPanel);
    }

    public void ShowOnePlayer()
    {
        SwitchPanel(onePlayePanel);
    }

    public void ShowTwoPlayer()
    {
        SwitchPanel(twoPlayePanel);
    }
    
    public void ShowThreePlayer()
    {
        SwitchPanel(threePlayePanel);
    }    

    public void ShowFourPlayer()
    {
        SwitchPanel(fourPlayePanel);
    }
    
    public void Show2VS2Player()
    {
        SwitchPanel(_2VS2PlayePanel);
    }

    private void SwitchPanel(GameObject newPanel)
    {
        if (currentPanel != null)
            currentPanel.SetActive(false);

        newPanel.SetActive(true);
        currentPanel = newPanel;
    }
}
