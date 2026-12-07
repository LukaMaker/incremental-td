using UnityEngine;
using UnityEngine.SceneManagement;

public class ButtonChangeScene : ButtonEvent
{
    [SerializeField] private string scene;
    public override void Click()
    {
        SceneManager.LoadScene(scene);
    }

    public override void ResetButton()
    {
        return;
    }
}
