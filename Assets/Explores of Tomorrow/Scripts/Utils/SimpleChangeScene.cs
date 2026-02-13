using UnityEngine;
using UnityEngine.SceneManagement;

public class SimpleChangeScene : MonoBehaviour
{
    [SerializeField]
    private int _id;
    private int Id => _id;

    public void ChangeScene()
    {
        SceneManager.LoadScene(Id);
    }
}