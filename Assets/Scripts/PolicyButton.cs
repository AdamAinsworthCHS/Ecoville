using UnityEngine;
using UnityEngine.UI;

public class PolicyButton : MonoBehaviour
{
    private Button button;
    public GameObject policyObject;
    private Policy policy;
    private GameController gameController;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        button = this.GetComponent<Button>();
        button.onClick.AddListener(TaskOnClick);
        gameController = GameObject.Find("GameController").GetComponent<GameController>();
        policy = policyObject.GetComponent<Policy>();
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    void TaskOnClick()
    {
        //when pressed implement policy
        if (gameController.uiPause == false)
        {
            if (gameController.actions > 0)
            {
                if (
                policy.revenueCost <= gameController.revenue &&
                policy.moneyCost <= gameController.money &&
                policy.politicalPowerCost <= gameController.politicalPower &&
                policy.enviroscoreCost <= gameController.enviroscore &&
                policy.enviroscoreGrowthCost <= gameController.enviroscoreGain
                )
                {
                    gameController.actions -= 1;
                    gameController.revenue -= policy.revenueCost;
                    gameController.money -= policy.moneyCost;
                    gameController.politicalPower -= policy.politicalPowerCost;
                    gameController.enviroscore -= policy.enviroscoreCost;
                    gameController.enviroscoreGain -= policy.enviroscoreGrowthCost;

                    gameController.revenue += policy.revenueGain;
                    gameController.money += policy.moneyGain;
                    gameController.politicalPower += policy.politicalPowerGain;
                    gameController.enviroscore += policy.enviroscoreGain;
                    gameController.enviroscoreGain += policy.enviroscoreGrowthGain;
                }
            }
        }
    }
}
