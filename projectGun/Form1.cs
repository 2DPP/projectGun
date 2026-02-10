using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Windows.Forms;

namespace projectGun
{
    public partial class Form1 : Form
    {
        // ===== GAME STATE =====
        int maxAmmo = 6;
        int ammo = 6;
        int score = 0;
        bool isReloading = false;
        bool showFireFrame = false;
        

        // ===== SIZES  =====
        int gunWidth = 100;
        int gunHeight = 100;
        int crosshairSize = 50;

        // ===== POSITIONS  =====
        Point mousePos;
        Point crosshairPos;
        Point gunPos;
        int gunOffsetX = 50;
        int gunOffsetY = -30;
        int reloadYOffset = 20;

        // ===== IMAGES =====
        Image gunIdle;
        Image gunFire;
        Image gunReload;
        Image crosshairImg;

        // ===== TIMERS =====
        Timer fireTimer;
        Timer reloadTimer;
        Timer gifTimer;
        Timer enemySpawnTimer;

        // ===== ENEMIES =====
        List<Enemy> enemies = new List<Enemy>();
        Random rng = new Random();

        public Form1()
        {
            InitializeComponent();

            DoubleBuffered = true;
            SetStyle(ControlStyles.AllPaintingInWmPaint |
                     ControlStyles.UserPaint |
                     ControlStyles.OptimizedDoubleBuffer, true);

            Cursor.Hide();

            // Load images
            gunIdle = Properties.Resources.gunIdle;
            gunFire = Properties.Resources.gunFire;
            gunReload = Properties.Resources.gunReload;
            crosshairImg = Properties.Resources.crosshair;

            // GIF timer
            gifTimer = new Timer();
            gifTimer.Interval = 30;
            gifTimer.Tick += (s, e) =>
            {
                if (isReloading)
                {
                    ImageAnimator.UpdateFrames(gunReload);
                    Invalidate();
                }
            };

            // Enemy spawn timer
            enemySpawnTimer = new Timer();
            enemySpawnTimer.Interval = 2000; // spawn every 2 seconds
            enemySpawnTimer.Tick += (s, e) => SpawnEnemy();
            enemySpawnTimer.Start();

            MouseMove += Form1_MouseMove;
            MouseDown += Form1_MouseDown;
        }

        // ===== MOUSE MOVE =====
        private void Form1_MouseMove(object sender, MouseEventArgs e)
        {
            mousePos = e.Location;

            crosshairPos = new Point(
                mousePos.X - crosshairSize / 2,
                mousePos.Y - crosshairSize / 2
            );

            gunPos = new Point(
                mousePos.X + gunOffsetX,
                mousePos.Y + gunOffsetY
            );

            Invalidate();
        }

        // ===== MOUSE CLICK =====
        private void Form1_MouseDown(object sender, MouseEventArgs e)
        {
            if (isReloading) return;

            if (ammo <= 0)
            {
                Reload();
                return;
            }

            Shoot();
        }

        // ===== SHOOT =====
        private void Shoot()
        {
            ammo--;
            foreach (var enemy in enemies)
            {
                if (enemy.IsHit(mousePos))
                {
                    enemy.TakeDamage();
                    score += 10; // increment score per hit
                    break; // one hit per shot
                }
            }

            showFireFrame = true;
            Invalidate();

            fireTimer?.Stop();
            fireTimer = new Timer();
            fireTimer.Interval = 120;
            fireTimer.Tick += (s, e) =>
            {
                showFireFrame = false;
                Invalidate();
                fireTimer.Stop();
            };
            fireTimer.Start();
        }

        // ===== RELOAD =====
        private void Reload()
        {
            isReloading = true;

            ImageAnimator.Animate(gunReload, null);
            gifTimer.Start();
            Invalidate();

            reloadTimer?.Stop();
            reloadTimer = new Timer();
            reloadTimer.Interval = 2000;
            reloadTimer.Tick += (s, e) =>
            {
                ammo = maxAmmo;
                isReloading = false;

                gifTimer.Stop();
                ImageAnimator.StopAnimate(gunReload, null);

                Invalidate();
                reloadTimer.Stop();
            };
            reloadTimer.Start();
        }

        // ===== SPAWN ENEMY =====
        private void SpawnEnemy()
        {
            int x = rng.Next(50, this.ClientSize.Width - 150);
            int y = rng.Next(50, this.ClientSize.Height - 150);

            enemies.Add(new Enemy(x, y, 100, 100, Properties.Resources.enemyZombie));
        }

        // ===== KEEP ASPECT RATIO =====
        private Rectangle FitImage(Image img, int x, int y, int w, int h)
        {
            float imgRatio = (float)img.Width / img.Height;
            float boxRatio = (float)w / h;

            if (imgRatio > boxRatio)
            {
                int nh = (int)(w / imgRatio);
                return new Rectangle(x, y + (h - nh) / 2, w, nh);
            }
            else
            {
                int nw = (int)(h * imgRatio);
                return new Rectangle(x + (w - nw) / 2, y, nw, h);
            }
        }

        // ===== DRAW EVERYTHING =====
        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            Graphics g = e.Graphics;

            g.InterpolationMode = InterpolationMode.NearestNeighbor;
            g.PixelOffsetMode = PixelOffsetMode.HighQuality;

            // 1️D Draw enemies
            foreach (var enemy in enemies)
            {
                enemy.Draw(g);
            }

            // 2️D Draw ammo & score
            g.DrawString(
                $"Ammo: {ammo}/{maxAmmo}   Score: {score}",
                new Font("Consolas", 14, FontStyle.Bold),
                Brushes.Black,
                new PointF(10, 10)
            );

            // 3️D Draw gun
            Image currentGun =
                isReloading ? gunReload :
                showFireFrame ? gunFire :
                gunIdle;

            int drawY = gunPos.Y + (isReloading ? reloadYOffset : 0);

            Rectangle gunBox = new Rectangle(
                gunPos.X,
                drawY,
                gunWidth,
                gunHeight
            );

            g.DrawImage(currentGun, FitImage(currentGun,
                gunBox.X, gunBox.Y, gunBox.Width, gunBox.Height));

            // 4️D Draw crosshair last
            g.DrawImage(crosshairImg,
                new Rectangle(
                    crosshairPos.X,
                    crosshairPos.Y,
                    crosshairSize,
                    crosshairSize
                ));
        }
    }
}
