using MaskTransitions;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class MenuControllerUI : MonoBehaviour
{
    [SerializeField] private Button _playButton;
    [SerializeField] private Button _quitButton;

    private void Awake()
    {
        _playButton.onClick.AddListener(() =>
        {
            TransitionManager.Instance.LoadLevel(Const.SceneNames.GAME_SCENE);
           
        });

        _quitButton.onClick.AddListener(() =>
        {
            Debug.Log("Oyundan çıkılıyor");
            Application.Quit();
        });
    }
}
