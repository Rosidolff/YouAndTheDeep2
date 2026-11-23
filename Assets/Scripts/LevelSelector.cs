using UnityEngine;
using UnityEngine.UI;


/// <summary>
/// Enables only the level buttons the player has already unlocked. A level is unlocked when the
/// finish line of the level before it is crossed; locked levels show in grey and can't be clicked.
/// </summary>
public class LevelSelector : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        // Get the highest unlocked level from PlayerPrefs
        int unLockedLevel = PlayerPrefs.GetInt("UnlockedLevel", 1); 

        //Get the Layout Group gameobject with all the levels buttons
        Transform levels = transform.GetChild(0);

        for (int i = 0; i < levels.childCount; i++)
        {
            Button levelButton = levels.GetChild(i).GetComponent<Button>();
            // Enable the button if the level is unlocked
            bool unlocked = i < unLockedLevel;
            levelButton.interactable = unlocked;
            if (unlocked) continue;

            // The button only greys its target graphic, so the other texts of the level are greyed here
            foreach (Graphic graphic in levelButton.GetComponentsInChildren<Graphic>())
            {
                if (graphic != levelButton.targetGraphic) graphic.color *= levelButton.colors.disabledColor;
            }
        }

    }

 
}
