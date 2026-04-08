using Unity.VisualScripting;
using UnityEditor;
using UnityEngine;

public class Fret : MonoBehaviour
{
    [SerializeField] float elapsedTime;
    [SerializeField] float duration;
    [SerializeField] float defaultTime;
    [SerializeField] float defaultY;
    bool isUp;
    bool isDown;
    public bool isActive;
    bool isTargetCollide;
    public GameObject currentNote;
    [SerializeField] Scoring scoring;

    void Start()
    {
        var temp = GameObject.FindGameObjectWithTag("EH");
        scoring = temp.GetComponent<Scoring>();
    }

    // Update is called once per frame
    void Update()
    {
        if (isTargetCollide)
        {
            if (isUp)
            {             
                elapsedTime += Time.deltaTime;
                float left = (elapsedTime / (currentNote.GetComponent<Note>().duration / 3));
                transform.position = new Vector3(transform.position.x, Mathf.Lerp(transform.position.y, defaultY + 0.6f, left), transform.position.z);
                if (elapsedTime >= currentNote.GetComponent<Note>().duration)
                {
                    Destroy(currentNote);
                    scoring.AddScore(25);
                    scoring.AddStreak(1);
                    currentNote = null;
                    isDown = true;
                    isUp = false;
                    isTargetCollide = false;

                }

            }
        }
        if (isDown)
        {
            elapsedTime += Time.deltaTime;
            float left = (elapsedTime / duration);
            transform.position = new Vector3(transform.position.x, Mathf.Lerp(transform.position.y, defaultY, left), transform.position.z);
            if (elapsedTime >= duration)
            {
                isDown = false;
                elapsedTime = 0;
                isTargetCollide = false;

            }
        }

    }

    public void CallStrum()
    {
        if (isTargetCollide)
        {
            isUp = true;
        }
    }

    public void SetActive(bool condition)
    {
        isActive = condition;
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.transform.tag == "Note" && isActive)
        {
            isTargetCollide = true;
            currentNote = other.gameObject;
        }
    }

    void OnTriggerExit(Collider other)
    {
        if (other.transform.tag == "Note" && currentNote == other && elapsedTime >= currentNote.GetComponent<Note>().duration)
        {
            isTargetCollide = false;
        }
    }
}
