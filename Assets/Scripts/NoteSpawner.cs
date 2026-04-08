using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class NoteSpawner : MonoBehaviour
{
    bool cooldown;
    [SerializeField] GameObject Note;
    public ControlManager CM;
    List<Fret> frets = new List<Fret>();
    int random;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        cooldown = true;
        var temp = GameObject.FindGameObjectWithTag("EH");
        CM = temp.GetComponent<ControlManager>();
        frets = CM.GetFrets();
    }

    // Update is called once per frame
    void Update()
    {
        if (cooldown)
        {
            random = Random.Range(0, frets.Count);
            for (int i = 0; i < random; i++)
            {
                int random2 = Random.Range(0,frets.Count);
                GameObject temp = Instantiate(Note, new Vector3(-25, 0.13f, frets[random2].transform.position.z), Quaternion.identity);
                temp.GetComponent<MeshRenderer>().material.color = frets[random2].GetComponent<MeshRenderer>().material.color;
            }
            StartCoroutine(ResetCooldown());
        }    
    }

    IEnumerator ResetCooldown()
    {
        cooldown = false;
        yield return new WaitForSeconds(2);
        cooldown = true;
    }
}
