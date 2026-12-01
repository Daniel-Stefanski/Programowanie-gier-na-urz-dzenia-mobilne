
using UnityEngine;

public class Hazard : MonoBehaviour
{
    private void OnTriggerStay2D(Collider2D other)
    {
        if (other.GetComponent<StudentController>() == null)
            return;

        if (GameManager.Instance == null)
            return;

        GameManager.Instance.DamagePlayer();
    }
}