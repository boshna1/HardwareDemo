using UnityEngine;
using System.Collections.Generic;
using System.Linq;
using UnityEngine.UIElements;

public class ControlManager : MonoBehaviour
{
    public List<Fret> frets = new List<Fret>();
    List<FretColorSwitch> subFret = new List<FretColorSwitch>();
    public float speed;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        var temp = Object.FindObjectsByType(typeof(Fret), FindObjectsSortMode.InstanceID);
        
        foreach (Fret fret in temp)
        {
            Debug.Log(fret);
            frets.Add(fret);
            subFret.Add(fret.transform.GetChild(0).GetComponent<FretColorSwitch>());
        }

    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.T))
        {
            inputCalled(0, true);
        }
        if (Input.GetKeyDown(KeyCode.R))
        {
            inputCalled(1, true);
        }
        if (Input.GetKeyDown(KeyCode.E))
        {
            inputCalled(2, true);
        }
        if (Input.GetKeyDown(KeyCode.W))
        {
            inputCalled(3, true);
        }
        if (Input.GetKeyDown(KeyCode.Q))
        {
            inputCalled(4, true);
        }
        if (Input.GetKeyDown(KeyCode.UpArrow) || Input.GetKeyDown(KeyCode.DownArrow))
        {
            inputCalled(5, true);
        }


        if (Input.GetKeyUp(KeyCode.T))
        {
            inputCalled(0, false);
        }
        if (Input.GetKeyUp(KeyCode.R))
        {
            inputCalled(1, false);
        }
        if (Input.GetKeyUp(KeyCode.E))
        {
            inputCalled(2, false);
        }
        if (Input.GetKeyUp(KeyCode.W))
        {
            inputCalled(3, false);
        }
        if (Input.GetKeyUp(KeyCode.Q))
        {
            inputCalled(4, false);
        }
        if (Input.GetKeyUp(KeyCode.UpArrow) || Input.GetKeyUp(KeyCode.DownArrow))
        {
            inputCalled(5, false);
        }

    }

    public void inputCalled(int order, bool condition)
    {
        if (order < 5)
        {
            subFret[order].SetColor(condition);
            frets[order].SetActive(condition);
        }
        if (order == 5 || order == 6)
        {
            for (int i = 0; i < 5; i++)
            {
                if (frets[i].isActive)
                {
                    frets[i].CallStrum();
                }
            }
        }
    }

    public List<Fret> GetFrets()
    {
        return frets;
    }
}
