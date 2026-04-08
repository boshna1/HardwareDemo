using UnityEngine;

public class FretColorSwitch : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        GetComponent<MeshRenderer>().material.color = Color.gray;
    }

    public void SetColor(bool condition)
    {
        if (condition)
        {
            GetComponent<MeshRenderer>().material.color = transform.parent.GetComponent<MeshRenderer>().material.color;
        }
        if (!condition)
        {
            GetComponent<MeshRenderer>().material.color = Color.gray;
        }
    }
}
