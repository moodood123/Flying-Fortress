using UnityEngine;

public class PauseMenuHandler : MonoBehaviour
{
    [SerializeField] private GameObject _pauseMenu;

    private bool _isPaused;
    
    private void Start()
    {
        HidePauseMenu();
    }
    
    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Tab))
        {
            if (_isPaused) HidePauseMenu();
            else ShowPauseMenu();
        }
    }

    private void ShowPauseMenu()
    {
        _isPaused = true;
        _pauseMenu.SetActive(true);
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    private void HidePauseMenu()
    {
        _isPaused = false;
        _pauseMenu.SetActive(false);
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }
}
