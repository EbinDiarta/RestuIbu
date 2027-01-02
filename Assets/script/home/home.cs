using UnityEngine;
using UnityEngine.SceneManagement;

public class home : MonoBehaviour
{
    public void Mulai(string namaScene)
    {
        SceneManager.LoadScene(namaScene);
    }

    public void KeluarGame()
{
    Application.Quit();
}
}