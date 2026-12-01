using UnityEngine;
using UnityEngine.SceneManagement;

namespace ExplorersOfTomorrow.Utils
{
    public class BackButton : MonoBehaviour
    {
        public void Back()
        {
            SceneManager.LoadScene("MapSelection");
        }
    }
}
