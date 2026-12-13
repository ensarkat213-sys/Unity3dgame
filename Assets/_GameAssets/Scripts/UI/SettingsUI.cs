using DG.Tweening;
using MaskTransitions;
using UnityEditorInternal;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.UIElements;

public class SettingsUI : MonoBehaviour
{
    [Header("References")]
  
    [SerializeField] private GameObject _settingsPopupObject;
    [SerializeField] private GameObject _blackBackgroundObject; 


    [Header("Buttons")]
    [SerializeField] private UnityEngine.UI.Button _settingsButton;
    [SerializeField] private UnityEngine.UI.Button _musicButton;
    [SerializeField] private UnityEngine.UI.Button _soundButton;
    [SerializeField] private UnityEngine.UI.Button _resumeButton;

    [SerializeField] private UnityEngine.UI.Button _mainMenuButton;

    [Header("Settings")]
    [SerializeField] private float _animationDuration;

    private UnityEngine.UI.Image _blackBackgorundImage;

    private void Awake()
    {
        _blackBackgorundImage = _blackBackgroundObject.GetComponent<UnityEngine.UI.Image>();
        _settingsPopupObject.transform.localScale = Vector3.zero;

        _settingsButton.onClick.AddListener(OnSettingsButtonClicked);
        _resumeButton.onClick.AddListener(OnResumeButtonClicked);

        _mainMenuButton.onClick.AddListener(() =>
        {
            TransitionManager.Instance.LoadLevel(Const.SceneNames.MENU_SCENE);
        });
    }

    private void OnSettingsButtonClicked()
    {
        GameManager.Instance.ChangeGameState(GameState.Pause);

        _blackBackgroundObject.SetActive(true); 
        _settingsPopupObject.SetActive(true);

        _blackBackgorundImage.DOFade(0.8f, _animationDuration).SetEase(Ease.Linear);

        _settingsPopupObject.transform.DOScale(1.5f, _animationDuration).SetEase(Ease.OutBack);
    }

    private void OnResumeButtonClicked()
    {
        
        _blackBackgorundImage.DOFade(0f, _animationDuration).SetEase(Ease.Linear);
        _settingsPopupObject.transform.DOScale(0f, _animationDuration).SetEase(Ease.OutExpo).OnComplete(() =>
        {
            GameManager.Instance.ChangeGameState(GameState.Resume);
            _blackBackgroundObject.SetActive(false);
            _settingsPopupObject.SetActive(false);
        });
    }



}
