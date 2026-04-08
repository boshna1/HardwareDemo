using UnityEngine;

public class Miss : MonoBehaviour
{
    [SerializeField] Scoring s;


    void OnTriggerEnter(Collider other)
    {
       if (other.transform.tag == "Note")
       {
            s.ResetStreak();
            Destroy(other.gameObject);
            s.strike++;
       }
    }
}
