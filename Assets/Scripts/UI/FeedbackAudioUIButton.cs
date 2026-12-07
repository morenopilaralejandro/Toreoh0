using UnityEngine;
using UnityEngine.UI;

public class FeedbackAudioUIButton : MonoBehaviour
{
    [SerializeField] private Button button;
    [SerializeField] private string sfxClick = "sfx-ui_tap";

    private void Awake() 
    {
        button.onClick.AddListener(OnButtonClicked);
    }

    private void OnDestroy() 
    {
        button?.onClick.RemoveListener(OnButtonClicked);
    }

    private void OnButtonClicked()
    {
        _ = AudioManager.Instance.SfxUI.Play(sfxClick);    
    }
}
