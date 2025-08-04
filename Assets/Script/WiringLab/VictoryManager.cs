using UnityEngine;

public class VictoryManager : MonoBehaviour
{
    public static VictoryManager Instance;

    public GameObject VictoryPanel;
    public Animator VictoryPanelAnim;

    private int bulbsOn = 0;
    private int totalBulbs = 0;

    private bool victoryTriggered = false;

    void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    void Start()
    {
        // Set expected bulb count based on the current level
        switch (LevelManager.instance.currentLevel)
        {
            case LevelManager.LevelType.Level_1L1SW:
                totalBulbs = 1;
                break;

            case LevelManager.LevelType.Level_2L2GANGSW:
                totalBulbs = 2;
                break;

            case LevelManager.LevelType.Level_3L3GANGSW:
                totalBulbs = 3;
                break;


        }
    }

    public void BulbTurnedOn()
    {
        bulbsOn++;
        Debug.Log($"Bulb turned on. Total: {bulbsOn}/{totalBulbs}");

        if (bulbsOn >= totalBulbs && !victoryTriggered)
        {
            TriggerVictory();
        }
    }

    public void BulbTurnedOff()
    {
        bulbsOn = Mathf.Max(0, bulbsOn - 1);
        if (bulbsOn < totalBulbs)
        {
            victoryTriggered = false; // Allow retrigger if turned off
        }
    }

    private void TriggerVictory()
    {
        victoryTriggered = true;

        if (VictoryPanelAnim != null)
        {
            VictoryPanelAnim.SetTrigger("open");
        }
        
    }
}
