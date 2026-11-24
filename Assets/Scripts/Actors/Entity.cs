using UnityEngine;

public class Entity : MonoBehaviour
{
    protected int HpMax, Hp;
    protected int speed;
    protected int attackSpeed;
    protected bool isAlive;
    protected Vector2 Coord;

    public void takeDamage(int damage) {
        if (Hp<= damage) {
            Hp = 0;
            isAlive = false;
        }
        else Hp -= damage;
    }
}
