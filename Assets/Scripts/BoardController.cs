using UnityEngine;

public class BoardController : MonoBehaviour
{
    [SerializeField] private Rigidbody rb;
    [SerializeField] private Transform leftPoint;
    [SerializeField] private Transform rightPoint;
    [SerializeField] private float forceAmount = 5f;
    [SerializeField] private float inputZoneHeghit = 0.4f;

    void Update()
    {
        if (Input.touchCount > 0)
        {
            Touch touch = Input.GetTouch(0);

            if (touch.phase == TouchPhase.Began)
            {
                Vector2 touchPos = touch.position;
                float midX = Screen.width / 2f;

                if (touchPos.y < Screen.height * inputZoneHeghit)
                {
                    if (touchPos.x < midX)
                    { 
                        TiltLeft(); 
                    }
                    else
                    {
                        TiltRight();
                    }
                        
                }
            }
        }

#if UNITY_EDITOR || UNITY_STANDALONE
        if (Input.GetMouseButtonDown(0))
        {
            Vector2 mousePos = Input.mousePosition;

            if (mousePos.y < Screen.height * 0.4f)
            {
                if (mousePos.x < Screen.width / 2f)
                    TiltLeft();
                else
                    TiltRight();
            }
        }
#endif
    }

    void TiltLeft()
    {
        rb.AddForceAtPosition(Vector3.up * forceAmount, leftPoint.position, ForceMode.Impulse);
    }

    void TiltRight()
    {
        rb.AddForceAtPosition(Vector3.up * forceAmount, rightPoint.position, ForceMode.Impulse);
    }
}
