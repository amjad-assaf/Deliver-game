using UnityEngine;
using UnityEngine.InputSystem;
using TMPro;
public class Driver : MonoBehaviour
{
    [SerializeField] float steerspeed=260f;
    [SerializeField] float currentspeed=80f;
    [SerializeField] float boostspeed=120f;
    [SerializeField] float regularspeed =80f; 
    bool Boosted;//To check if the car is boosted or not.
    [SerializeField] TMP_Text boostText; //for the text to apper.
    void Start() {
        boostText.gameObject.SetActive(false);
    }
    private void OnTriggerEnter2D(Collider2D other) {
        if (other.CompareTag("Boost")&&!Boosted)
        {
        currentspeed=boostspeed;
        boostText.gameObject.SetActive(true);
        Boosted=true;
        Destroy(other.gameObject,0.1f);
        }
        //this trigger is to boost the car, and the if statement is for checking wether the car is already boosted or not.
    }
   private void OnCollisionEnter2D(Collision2D other) {
        
        currentspeed=regularspeed;
        Boosted=false;
        boostText.gameObject.SetActive(false);
        //this collision reset the car speed to normal and removes the text from the screen.
   }

   
    void Update()
    {   
        float steer=0f;
        float move=0f;
        if (Keyboard.current.wKey.isPressed)//to move forward.
        {
            move=0.1f;
        }
        if (Keyboard.current.dKey.isPressed&&Keyboard.current.wKey.isPressed) //to move forward and right. // the and statement is to prevent the car spin while it is stoped -logic-
        {
            steer=-1f;
        }
        if (Keyboard.current.dKey.isPressed&&Keyboard.current.sKey.isPressed)//to move backward and right.
        {
            steer=1f;
        }
        if (Keyboard.current.aKey.isPressed&&Keyboard.current.wKey.isPressed)//to move forward and left.
        {
            steer=1f;
        }
        if (Keyboard.current.aKey.isPressed&&Keyboard.current.sKey.isPressed)//to move backward and left.
        {
            steer=-1f;
        }
        if (Keyboard.current.sKey.isPressed)//to move backwards.
        {
            move=-0.1f;
        }
        
        float forword = move * currentspeed * Time.deltaTime;//these two variables is to calculate the speed and steering with Time.deltaTime indivisually rather than just putting them in the rotate and translate functions.
        float steering= steer * steerspeed * Time.deltaTime;
        
        transform.Rotate(0,0,steering);
        transform.Translate(0,forword,0);
        
    }
    
}
