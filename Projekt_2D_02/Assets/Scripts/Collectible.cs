
using UnityEngine;

public enum StudyResourceType
{
    Notatki,
    Fiszki,
    Pendrive
}

public class Collectible : MonoBehaviour
{
    [SerializeField]
    private StudyResourceType resourceType;

    private bool collected;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (collected)
            return;

        if (other.GetComponent<StudentController>() == null)
            return;

        if (GameManager.Instance == null ||
            !GameManager.Instance.CanPlay)
            return;

        collected = true;

        GameManager.Instance.CollectResource();

        Destroy(gameObject);
    }
}