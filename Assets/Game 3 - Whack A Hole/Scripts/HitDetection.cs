using System.Collections;
using UnityEngine;

public class HitDetection : MonoBehaviour
{
    [SerializeField] private GameObject hitEffectPrefab;

    [SerializeField] private ScoreManager scoreManager;
    
    [SerializeField] private int scorePerPunch = 1;

    void Update()
    {
        if (Input.GetMouseButtonDown(0))
        {
            Vector2 worldPoint = Camera.main.ScreenToWorldPoint(Input.mousePosition);

            StartCoroutine(PlayHitEffect(worldPoint));

            RaycastHit2D hit = Physics2D.Raycast(worldPoint, Vector2.zero);

            if (hit.collider != null && hit.collider.CompareTag("Enemy"))
            {
                Debug.Log("Squirrel hit!");
                Squirrel s = hit.collider.gameObject.GetComponent<Squirrel>();

                if (s != null && s.GetColor().ToUpper().Equals("BLUE") && !s.GetIsHitted())
                {
                    s.GetHit();
                    scoreManager.ChangeScore((int)PlayerColor.Color.BLUE, scorePerPunch);

                }
                else if (s != null && s.GetColor().ToUpper().Equals("RED") && !s.GetIsHitted())
                {
                    s.GetHit();
                    scoreManager.ChangeScore((int)PlayerColor.Color.RED, scorePerPunch);
                }
            }
        }
    }
    

    IEnumerator PlayHitEffect(Vector2 position)
    {
        GameObject effect = Instantiate(hitEffectPrefab, position, Quaternion.identity);
        yield return new WaitForSeconds(1f);
        Destroy(effect);
    }
}

