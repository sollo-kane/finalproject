using UnityEngine;
using UnityEngine.SceneManagement; // Hii ni muhimu kwa ajili ya kubadilisha scenes
public class MainMenuManager : MonoBehaviour
{

    // Kazi hii itaitwa tutakapobofya kitufe cha 'Anza Sasa'
    public void StartGame()
    {
        // Tunapanga kubadilisha kwenda kwenye scene inayoitwa "CategorySelection"
        // Tutatengeneza scene hii kwenye hatua inayofuata
        SceneManager.LoadScene("CategorySelection");
    }

}
