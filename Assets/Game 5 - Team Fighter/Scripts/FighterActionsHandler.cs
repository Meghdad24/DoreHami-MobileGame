using System.Collections;
using UnityEngine;

public class FighterActionsHandler : MonoBehaviour
{
    [SerializeField] private VirtualButton attackButton;
    [SerializeField] private VirtualButton emergencyDefeatButton;
    [SerializeField] private RectangleRollerHandler rollerHandler;
    [SerializeField] private PlayerFighter fighter;
    [SerializeField] private PlayerFighter enemy;
    
    private bool canAttack = true;
    private bool canEmergencyDefeat = true;

    [SerializeField] private float guardTime;
    [SerializeField] private float coolDownTime;

    void Update()
    {
        if (attackButton.IsClicked() && canAttack)
        {
            StartCoroutine(AttackCoroutine());
        }

        if (emergencyDefeatButton.IsClicked() && canEmergencyDefeat)
        {
            StartCoroutine(EmergencyDefeatCoroutine());
        } else if (!canEmergencyDefeat)
        {
            Debug.Log("Cool down...");
        }
    }

    IEnumerator AttackCoroutine()
    {
        Debug.Log("Button clicked!");
        
        canAttack = false;
        
        rollerHandler.TryRollAction(
            onSuccess: () => fighter.Attack(enemy),
            onFail: () => Debug.Log("Attack Missed...")
        );
                
        yield return new WaitForSeconds(0.5f);
        canAttack = true;
    }

    IEnumerator EmergencyDefeatCoroutine()
    {
        canEmergencyDefeat = false;
        fighter.ClosingGuard();
        yield return new WaitForSeconds(guardTime);
        fighter.OpeningGuard();
        yield return new WaitForSeconds(coolDownTime);
        canEmergencyDefeat = true;
    }
}
