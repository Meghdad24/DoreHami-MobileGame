using UnityEngine;

public class DefenderActionsHandler : MonoBehaviour
{
    [SerializeField] private RectSuccessZoneHandler rectSuccessZoneHandler;

    [SerializeField] private VirtualButton healthButton;
    [SerializeField] private VirtualButton supportButton;
    [SerializeField] private CircleRollerHandler circleRollerHandler;

    [SerializeField] private PlayerFighter friendPlayer;
    [SerializeField] private float healAmount;


    // Update is called once per frame
    void Update()
    {
        if (supportButton.IsClicked())
        {
            circleRollerHandler.TryRollAction(
            onSuccess: () => rectSuccessZoneHandler.IncreaseWidth(),
            onFail: () => rectSuccessZoneHandler.DecreaseWidth());
        }

        if (healthButton.IsClicked())
        {
            circleRollerHandler.TryRollAction(
                onSuccess: () => friendPlayer.Heal(healAmount),
                onFail: () => Debug.Log("Heal Fail..."));
        }
    }
}
