using UnityEngine;

public class Triggers : MonoBehaviour
{
    bool packagepickedup=false;//to check if the player/car has the package.
    [SerializeField] float time=0.1f;
    //bool Boosted=false;
    private void OnTriggerEnter2D(Collider2D other) {
        if (other.CompareTag("Package")&&!packagepickedup)//this if statement checks if the player/car has the package or not when he is hovering on a package object.
        {
            Debug.Log("Package picked up");
            packagepickedup=true;
            Destroy(other.gameObject,time);
            GetComponent<ParticleSystem>().Play();
        }
        if (other.CompareTag("Customer")&&packagepickedup)//this if statement checks if the player/car has a package to diliver to customer when hovering on a customer object.
        {
            Debug.Log("Package Delivered");
            packagepickedup=false;
            GetComponent<ParticleSystem>().Stop();
            Destroy(other.gameObject,time);
        }
        
       

    }
   
}
