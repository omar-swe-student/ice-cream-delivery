
using UnityEngine;
using UnityEngine.InputSystem;
using TMPro;
public class Driver : MonoBehaviour
{
    [SerializeField]float currentSpeed=6.5f;
    [SerializeField]float steerSpeed=.1f;
    [SerializeField]float boostSpeed=13f;
    [SerializeField]float regularSpeed=6.5f;
    [SerializeField]TMP_Text boostText;




    void OnTriggerEnter2D(Collider2D collision)
        {
            if (collision.CompareTag("boost"))
            {
                currentSpeed=boostSpeed;
                boostText.gameObject.SetActive(true);
                Destroy(collision.gameObject);
            }
        }
    void OnCollisionEnter2D(Collision2D collision)
    {
            currentSpeed=regularSpeed;
            boostText.gameObject.SetActive(false);
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
      boostText.gameObject.SetActive(false);
    }

    // Update is called once per frame
    void Update()
    {
        float steer=0f;
        float move=0f;


        if (Keyboard.current.wKey.isPressed)
        {
            move=1f;
        }
        if (Keyboard.current.sKey.isPressed)
        {
            move=-1f;
        }
        if (Keyboard.current.aKey.isPressed)
        {
            steer=1f;
        }
         if (Keyboard.current.dKey.isPressed)
        {
           steer=-1f;
        }

        float moveAmount=move*currentSpeed*Time.deltaTime;
        float steerAmount=steer*steerSpeed*Time.deltaTime;

        transform.Rotate(0,0,steerAmount);
        transform.Translate(0,moveAmount,0);
    }
     
}
