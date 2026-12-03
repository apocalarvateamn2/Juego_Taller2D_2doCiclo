using UnityEngine;

public class PuzzleLabyrinth : MonoBehaviour
{
    [SerializeField] GameObject[] mazePieces;
    [SerializeField] GameObject[] disappearingMazePieces;
    private int fase = 0;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Enemy"))
        {
            if (fase < mazePieces.Length)
            {
                mazePieces[fase].SetActive(true);
            }

            if(fase < disappearingMazePieces.Length)
            {
                disappearingMazePieces[fase].SetActive(false);
            }

            fase++;

            Destroy(collision.gameObject);
        }
    }
}