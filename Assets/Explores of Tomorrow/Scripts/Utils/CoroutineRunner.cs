using System.Collections;
using UnityEngine;

namespace Explores_of_Tomorrow.Utils
{
    public class CoroutineRunner : MonoBehaviour
    {
        public void Run(IEnumerator runnable)
        {
            StartCoroutine(runnable);
        }
    }
}