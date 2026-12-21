using UnityEngine;

public class HItBoxAttack : MonoBehaviour
{


    // Update is called once per frame
    void Update()
    {
        
    }
        void OnTriggerEnter(Collider other)
    {
        Enemy enemy = other.GetComponentInParent<Enemy>();

        if (enemy != null)
        {
            enemy.Damage();
        }
    }

}
