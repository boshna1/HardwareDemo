using System.Collections;
using Unity.VisualScripting;
using UnityEngine;

public class NeckTilt : MonoBehaviour
{
    [SerializeField] GameObject neck;

    float roll;
    public float maxRoll;
    float yaw;
    public float maxYaw;
    [SerializeField] float speed;
    [SerializeField] float elapsedTime;
    [SerializeField] float duration;
    [SerializeField] Vector2 defaultRotation;
    bool isLerping;
    int modRoll;
    int modYaw;

     // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        isLerping = false;
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKey(KeyCode.LeftArrow))
        {
            modRoll = 1;
            elapsedTime = 0;
            isLerping = true;
        }
        if (Input.GetKey(KeyCode.RightArrow))
        {
            modRoll = -1;
            elapsedTime = 0;
            isLerping = true;
        }
        if (Input.GetKey(KeyCode.UpArrow))
        {
            modYaw = -1;
            elapsedTime = 0;
            isLerping = true;
        }
        if (Input.GetKey(KeyCode.DownArrow))
        {
            modYaw = 1;
            elapsedTime = 0;
            isLerping = true;
        }


        if (Input.GetKeyUp(KeyCode.LeftArrow))
        {
            modRoll = 0;
        }
        if (Input.GetKeyUp(KeyCode.RightArrow))
        {
            modRoll = 0;
        }
        if (Input.GetKeyUp(KeyCode.UpArrow))
        {
            modYaw = 0;
        }
        if (Input.GetKeyUp(KeyCode.DownArrow))
        {
            modYaw = 0;
        }
        if (Input.GetKey(KeyCode.None))
        {
            isLerping = false;
                elapsedTime += Time.deltaTime;
                float left = elapsedTime / duration;
                roll = Mathf.Lerp(roll, defaultRotation.x, left);
                yaw = Mathf.Lerp(yaw, defaultRotation.y, left);
                if (Mathf.Approximately(roll, 0) && (Mathf.Approximately(yaw, 0)))
                {
                    elapsedTime = 0;
                }
        }
        
        if (isLerping)
        {
            elapsedTime += Time.deltaTime;
            float left = elapsedTime / duration;
            roll = Mathf.Lerp(defaultRotation.x, modRoll * maxRoll, left);
            yaw = Mathf.Lerp(defaultRotation.y, modYaw * maxYaw, left);
            
        }
        neck.transform.eulerAngles = new Vector3(roll, 0, yaw);


    }

    public void rotateTrack(Vector2 axes)
    {
        roll = axes.x;
        yaw = axes.y;
    }
}

