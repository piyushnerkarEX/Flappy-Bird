using Unity.VisualScripting;
using Unity.VisualScripting.Dependencies.NCalc;
using UnityEngine;

public class PipeMiddleScript : MonoBehaviour
{
    public logicScript logic;
    void Start()
    {
        logic = GameObject.FindGameObjectWithTag("Logic").GetComponent<logicScript>();
    }

    // Update is called once per frame
    void Update()
    {
        
    }
     public void OnTriggerEnter2D(Collider2D Collision)
    {
        if(Collision.gameObject.layer == 3)
        {
            logic.addScore(1);
        }
        
    }
}
