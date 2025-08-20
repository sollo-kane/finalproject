using UnityEngine;
using UnityEngine.SceneManagement;

public class CategorySelectionManager : MonoBehaviour
{
    public void SelectCategory(string categoryName)
    {
        Debug.Log("Kategoria Iliyochaguliwa: " + categoryName);

        // Kwa sasa, tutabadilisha kwenda kwenye scene inayoitwa "GameLevel"
        // Tutatengeneza scene hii baada ya hatua hii.
        // Tunaweza pia kuhifadhi categoryName ili kuitumia kwenye GameLevel scene
        PlayerPrefs.SetString("SelectedCategory", categoryName); // Hifadhi jina la kategoria

        SceneManager.LoadScene("GameLevel");
    }

    // Kazi ya kurudi Main Menu (kama utahitaji button ya kurudi nyuma)
    public void BackToMainMenu()
    {
        SceneManager.LoadScene("MainMenu");
    }
}
