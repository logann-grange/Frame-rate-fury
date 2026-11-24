using UnityEngine;

public class Projectil : MonoBehaviour
{
    private bool isPlayerProjectil;
    private int speed;
    private int damage;
    private bool isAlive;

    public void hurtTarget(Entity target) {
        target.takeDamage(damage);
        isAlive = false;
    }
}
