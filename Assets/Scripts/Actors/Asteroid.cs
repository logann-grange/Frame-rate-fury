using UnityEngine;

public class Asteroid : Ennemy
{
   private int scale;

   private void move() 
   {
      Coord.y += speed; 
   }

   private void impact(Player player)
   {
      player.takeDamage(damage);
   }
}
