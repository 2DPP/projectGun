using System.Drawing;

namespace projectGun
{
    internal class Enemy
    {
        public Rectangle Hitbox;
        Image sprite;
        bool alive = true;

        public Enemy(int x, int y, int w, int h, Image img)
        {
            Hitbox = new Rectangle(x, y, w, h);
            sprite = img;
        }

        public void Draw(Graphics g)
        {
            if (!alive) return;
            g.DrawImage(sprite, Hitbox);
        }

        public bool IsHit(Point p)
        {
            return alive && Hitbox.Contains(p);
        }

        public void TakeDamage()
        {
            alive = false;
        }
    }
}
