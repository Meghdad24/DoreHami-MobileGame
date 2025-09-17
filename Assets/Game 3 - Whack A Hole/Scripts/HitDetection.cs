using System.Collections;
using UnityEngine;

public class HitDetection : MonoBehaviour
{
    [SerializeField] private GameObject hitEffectPrefab;

    [SerializeField] private ScoreManager scoreManager;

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

                if (s != null && s.GetColor().ToUpper().Equals("BLUE"))
                {
                    s.GetHit();
                    scoreManager.IncreaseScore(1);
                }
                else if (s != null && s.GetColor().ToUpper().Equals("RED"))
                {
                    s.GetHit();
                    scoreManager.IncreaseScore(2);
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

