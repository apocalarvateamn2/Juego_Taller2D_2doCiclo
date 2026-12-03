using UnityEngine;

public class TriggerAppear : MonoBehaviour
{
    [SerializeField] GameObject[] activatedObject;
    [SerializeField] GameObject[] desativatedObject;

    private bool alreadyActivated;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (alreadyActivated) return;

        if (collision.CompareTag("Player"))
        {
            alreadyActivated = true;

            foreach (GameObject obj in activatedObject)
            {
                if (obj != null) obj.SetActive(true);
            }

            foreach (GameObject obj in desativatedObject)
            {
                if (obj != null) obj.SetActive(false);
            }
        }
    }
}
