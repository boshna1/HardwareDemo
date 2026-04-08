using UnityEngine;
using UnityEngine.SceneManagement;

public class ReloadScene : MonoBehaviour
{
    [SerializeField] string sceneName;
    
    public void Reload()
    {
        SceneManager.LoadScene(sceneName);
    }
}
