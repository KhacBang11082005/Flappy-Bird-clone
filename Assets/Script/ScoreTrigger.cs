using UnityEngine;

public class ScoreTrigger : MonoBehaviour
{
    private bool scored = false;

    private void OnEnable()
    {
        scored = false;
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (!scored && collision.CompareTag("Bird"))
        {
            scored = true;
            ScoreManager.instance.AddScore();
        }
    }
}
