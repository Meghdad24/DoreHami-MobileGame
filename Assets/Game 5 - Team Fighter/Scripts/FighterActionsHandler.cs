using System.Collections;
using UnityEngine;

public class FighterActionsHandler : MonoBehaviour
{
    [SerializeField] private VirtualButton attackButton;
    [SerializeField] private VirtualButton emergencyDefeatButton;
    [SerializeField] private RollerHandler rollerHandler;
    [SerializeField] private PlayerFighter fighter;
    [SerializeField] private PlayerFighter enemy;
    private bool canAttack = true;

    void Update()
    {
        if (attackButton.IsClicked() && canAttack)
        {
            StartCoroutine(AttackCoroutine());
        }
    }

    IEnumerator AttackCoroutine()
    {
        Debug.Log("Button clicked!");
        canAttack = false;
        if (rollerHandler.CheckInsideZone())
            fighter.Attack(enemy);
                
        yield return new WaitForSeconds(0.5f);
        canAttack = true;
    }
}
