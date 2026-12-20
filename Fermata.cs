#title "Fermata: Out of Tune"
#version "0.2"
#saveid "fermata"
#tone Music "stage.tone"
using System;
using Vircon32;

static class Program
{
    const int PlayerWidth = 20;
    const int PlayerHeight = 28;
    const int FloorY = 312;
    const int BossX = 520;
    const int BossY = 240;
    const int BossWidth = 80;
    const int BossHeight = 72;
    const int BossHealthMax = 6;
    const int BossFirstFrame = 180;

    static readonly int[] StoneX = { 270, 340, 410 };
    static readonly bool[] Broken = { false, false, false };
    static readonly int[] DebrisX = { 180, 340, 500 };

    static int playerX;
    static float playerY;
    static float velocityY;
    static bool grounded;
    static bool slamming;
    static int facing;
    static int weapon;
    static bool kettleUnlocked;
    static int attackFrames;
    static int shockFrames;
    static int invincibleFrames;
    static int hits;
    static int slams;
    static int frame;
    static bool finished;

    static int bossHealth;
    static bool bossDefeated;
    static int bossFlash;
    static int attackCount;
    static int noticeFrames;

    static int Abs(int value) => value < 0 ? -value : value;

    static int BrokenCount()
    {
        int count = 0;
        foreach (bool value in Broken)
            if (value) count++;
        return count;
    }

    static void SetWeapon(int value)
    {
        if (value == 1 && !kettleUnlocked)
            return;
        weapon = value;
        Synth.VolumeVoice(3, weapon == 0 ? 15 : 0);
        Synth.VolumeVoice(4, weapon == 1 ? 15 : 0);
    }

    static void BreakNear(int center, int range)
    {
        for (int i = 0; i < StoneX.Length; i++)
            if (!Broken[i] && Abs(StoneX[i] + 12 - center) <= range)
                Broken[i] = true;
    }

    static void DoSlam()
    {
        slamming = false;
        shockFrames = 18;
        slams++;
        BreakNear(playerX + PlayerWidth / 2, 96);
        Synth.Sfx(Music.hit);
    }

    static void UnlockKettle()
    {
        bossDefeated = true;
        kettleUnlocked = true;
        noticeFrames = 180;
        SetWeapon(1);
        Synth.Sfx(Music.unlock);
    }

    static void DamageBoss()
    {
        if (bossDefeated || BrokenCount() < StoneX.Length)
            return;
        bossHealth--;
        bossFlash = 6;
        if (bossHealth <= 0)
        {
            bossHealth = 0;
            UnlockKettle();
        }
    }

    static bool ForkTouchesBoss(int center)
    {
        return center > BossX - 24 && center < BossX + BossWidth + 24 &&
               playerY + PlayerHeight > BossY && playerY < BossY + BossHeight;
    }

    static void UseWeapon()
    {
        if (attackFrames > 0)
            return;
        if (weapon == 0)
        {
            int center = playerX + PlayerWidth / 2 + facing * 34;
            attackFrames = 12;
            BreakNear(center, 42);
            if (ForkTouchesBoss(center))
                DamageBoss();
            Synth.Sfx(Music.hit);
        }
        else if (grounded)
            DoSlam();
        else
        {
            slamming = true;
            velocityY = 12.0f;
        }
    }

    static void Land(float y)
    {
        playerY = y;
        velocityY = 0.0f;
        grounded = true;
        if (slamming) DoSlam();
    }

    static void UpdatePlayer()
    {
        if (Gamepad.IsHeld(Button.Left))
        {
            playerX -= 3;
            facing = -1;
        }
        if (Gamepad.IsHeld(Button.Right))
        {
            playerX += 3;
            facing = 1;
        }
        if (playerX < 0) playerX = 0;
        if (playerX > 640 - PlayerWidth) playerX = 640 - PlayerWidth;

        if (Gamepad.IsPressed(Button.A) && grounded)
        {
            velocityY = -8.5f;
            grounded = false;
        }
        if (Gamepad.IsPressed(Button.X)) UseWeapon();

        float oldBottom = playerY + PlayerHeight;
        velocityY += 0.45f;
        playerY += velocityY;
        grounded = false;

        if (playerY + PlayerHeight >= FloorY)
            Land(FloorY - PlayerHeight);
        else if (velocityY >= 0.0f && oldBottom <= 240.0f && playerY + PlayerHeight >= 240.0f &&
                 playerX + PlayerWidth > 240 && playerX < 400)
            Land(240 - PlayerHeight);
        else if (velocityY >= 0.0f && oldBottom <= 176.0f && playerY + PlayerHeight >= 176.0f &&
                 playerX + PlayerWidth > 460 && playerX < 570)
            Land(176 - PlayerHeight);
    }

    static void HurtPlayer(bool respawn)
    {
        if (invincibleFrames > 0)
            return;
        hits++;
        invincibleFrames = 90;
        attackFrames = 0;
        slamming = false;
        Synth.Sfx(Music.hurt);
        if (respawn)
        {
            playerX = 80;
            playerY = FloorY - PlayerHeight;
            velocityY = 0.0f;
            grounded = true;
        }
        else
        {
            playerX -= 30;
            if (playerX < 0) playerX = 0;
            velocityY = -4.5f;
            grounded = false;
        }
    }

    static void UpdateHazard()
    {
        int phase = frame % 120;
        int rise = phase < 60 ? phase : 120 - phase;
        int hazardY = 150 + rise;
        if (playerX + PlayerWidth > 460 && playerX < 484 &&
            playerY + PlayerHeight > hazardY && playerY < hazardY + 24)
            HurtPlayer(true);
    }

    static void UpdateBoss()
    {
        if (bossDefeated)
            return;
        int bossFrame = frame - BossFirstFrame;
        if (bossFrame < 0)
            return;
        int phase = bossFrame % 360;
        int cycle = bossFrame / 360;
        if (phase == 0 || phase == 120 || phase == 240)
            attackCount++;
        if (phase == 60 || phase == 150 || phase == 280)
            Synth.Sfx(Music.slam);

        if (phase >= 60 && phase < 90)
        {
            int targetX = 140 + (cycle % 3) * 140;
            if (playerX + PlayerWidth > targetX - 35 && playerX < targetX + 35 &&
                playerY + PlayerHeight > 120)
                HurtPlayer(false);
        }

        if (phase >= 150 && phase < 240)
        {
            int waveX = BossX - (phase - 150) * 5;
            if (playerY + PlayerHeight >= FloorY - 10 &&
                playerX + PlayerWidth > waveX - 16 && playerX < waveX + 16)
                HurtPlayer(false);
        }

        if (phase >= 280)
            for (int i = 0; i < DebrisX.Length; i++)
            {
                int debrisY = (phase - 280) * 5 - i * 35;
                if (debrisY >= 0 && debrisY < FloorY - 20 &&
                    playerX + PlayerWidth > DebrisX[i] && playerX < DebrisX[i] + 20 &&
                    playerY + PlayerHeight > debrisY && playerY < debrisY + 20)
                    HurtPlayer(false);
            }
    }

    static void DrawStone(int x)
    {
        Video.FillRect(x, 280, 24, 32, Color.RGB(154, 108, 45));
        Video.FillRect(x + 4, 284, 16, 4, Color.RGB(218, 174, 85));
        Video.FillRect(x + 11, 290, 3, 18, Color.RGB(83, 55, 38));
    }

    static void DrawPlayer()
    {
        if (invincibleFrames > 0 && (frame / 3) % 2 == 0)
            return;
        int x = playerX;
        int y = (int)playerY;
        int scarf = weapon == 0 ? Color.Cyan : Color.Orange;
        Video.FillRect(x + 4, y, 12, 8, Color.RGB(238, 190, 145));
        Video.FillRect(x + 2, y + 8, 16, 14, Color.White);
        Video.FillRect(x + 5, y + 8, 10, 14, Color.RGB(35, 32, 48));
        Video.FillRect(x + 4, y + 22, 5, 6, Color.RGB(25, 24, 35));
        Video.FillRect(x + 12, y + 22, 5, 6, Color.RGB(25, 24, 35));
        Video.FillRect(facing > 0 ? x : x + 16, y + 8, 4, 12, scarf);
        Video.FillRect(facing > 0 ? x - 8 : x + 20, y + 10, 8, 4, scarf);
        Video.FillRect(facing > 0 ? x + 13 : x + 5, y + 3, 2, 2, Color.Black);
        if (attackFrames > 0)
            Video.FillRect(facing > 0 ? x + 20 : x - 16, y + 12, 16, 4, Color.Yellow);
    }

    static void DrawBoss()
    {
        if (bossDefeated)
        {
            Video.FillRect(BossX + 8, 282, 64, 30, Color.RGB(83, 55, 38));
            Video.FillRect(BossX, 292, 28, 8, Color.RGB(154, 108, 45));
            Video.FillRect(BossX + 54, 276, 26, 8, Color.RGB(154, 108, 45));
            return;
        }
        int body = bossFlash > 0 ? Color.White : Color.RGB(154, 108, 45);
        int metal = BrokenCount() < StoneX.Length ? Color.Cyan : Color.RGB(218, 174, 85);
        Video.FillRect(BossX + 8, BossY + 16, 64, 56, body);
        Video.FillRect(BossX, BossY + 8, 80, 12, metal);
        Video.FillRect(BossX + 16, BossY, 48, 8, Color.RGB(238, 220, 180));
        Video.FillRect(BossX + 36, BossY - 24, 8, 28, Color.RGB(83, 55, 38));
        Video.FillRect(BossX + 20, BossY - 28, 40, 8, metal);
        Video.FillRect(BossX + 22, BossY + 34, 8, 8, Color.Black);
        Video.FillRect(BossX + 50, BossY + 34, 8, 8, Color.Black);
        Video.FillRect(BossX + 30, BossY + 50, 20, 4, Color.RGB(83, 55, 38));
    }

    static void DrawBossAttacks()
    {
        if (bossDefeated)
            return;
        int bossFrame = frame - BossFirstFrame;
        if (bossFrame < 0)
            return;
        int phase = bossFrame % 360;
        int cycle = bossFrame / 360;

        if (phase < 60)
        {
            int targetX = 140 + (cycle % 3) * 140;
            Video.Print(targetX - 4, 96, ">");
            Video.FillRect(targetX - 35, FloorY - 4, 70, 4, Color.RGB(110, 45, 55));
        }
        else if (phase < 90)
        {
            int targetX = 140 + (cycle % 3) * 140;
            Video.FillRect(targetX - 6, 110, 12, FloorY - 118, Color.RGB(238, 220, 180));
            Video.FillRect(targetX - 35, FloorY - 8, 70, 8, Color.Orange);
        }

        if (phase >= 120 && phase < 150)
            Video.Print(BossX + 24, BossY - 44, "~ ~");
        else if (phase >= 150 && phase < 240)
        {
            int waveX = BossX - (phase - 150) * 5;
            Video.FillRect(waveX - 14, FloorY - 12, 28, 12, Color.Orange);
            Video.FillRect(waveX - 20, FloorY - 5, 40, 5, Color.Yellow);
        }

        if (phase >= 240 && phase < 280)
            for (int i = 0; i < DebrisX.Length; i++)
            {
                Video.Print(DebrisX[i] + 6, 72, ">");
                Video.FillRect(DebrisX[i], FloorY - 4, 20, 4, Color.RGB(110, 45, 55));
            }
        else if (phase >= 280)
            for (int i = 0; i < DebrisX.Length; i++)
            {
                int debrisY = (phase - 280) * 5 - i * 35;
                if (debrisY >= 0 && debrisY < FloorY - 20)
                {
                    Video.FillRect(DebrisX[i], debrisY, 20, 20, Color.RGB(130, 126, 140));
                    Video.FillRect(DebrisX[i] + 4, debrisY + 4, 12, 4, Color.White);
                }
            }
    }

    static void Draw()
    {
        Video.ClearScreen(Color.RGB(20, 17, 38));
        for (int x = 0; x < 640; x += 64)
            Video.FillRect(x + 8, 52, 48, 190, Color.RGB(28, 24, 48));
        Video.FillRect(0, FloorY, 640, 48, Color.RGB(48, 39, 58));
        Video.FillRect(0, FloorY, 640, 4, Color.RGB(190, 144, 62));
        Video.FillRect(240, 240, 160, 12, Color.RGB(112, 82, 48));
        Video.FillRect(460, 176, 110, 12, Color.RGB(112, 82, 48));
        for (int i = 0; i < StoneX.Length; i++)
            if (!Broken[i]) DrawStone(StoneX[i]);

        int phase = frame % 120;
        int rise = phase < 60 ? phase : 120 - phase;
        int hazardY = 150 + rise;
        Video.FillRect(470, 0, 4, hazardY, Color.RGB(130, 126, 140));
        Video.FillRect(460, hazardY, 24, 24, Color.RGB(176, 64, 64));

        DrawBossAttacks();
        DrawBoss();
        if (shockFrames > 0)
        {
            int radius = (18 - shockFrames) * 8;
            Video.FillRect(playerX + 10 - radius, FloorY - 5, radius * 2, 5, Color.Orange);
        }
        DrawPlayer();
        if (bossDefeated)
            Video.Print(606, 276, ">");

        Video.Print(12, 10, $"Stones {BrokenCount()}/3  Titan {bossHealth}/{BossHealthMax}  Hits {hits}");
        if (weapon == 0)
            Video.Print(12, 30, "Tuning Fork");
        else
            Video.Print(12, 30, "Kettle Slam");
        if (!kettleUnlocked)
            Video.Print(150, 30, "Kettle Slam locked");
        else if (!bossDefeated && BrokenCount() < StoneX.Length)
            Video.Print(150, 30, "Titan shielded");
        else if (!bossDefeated)
            Video.Print(150, 30, "Titan vulnerable");
        if (noticeFrames > 0)
            Video.Print(180, 52, "Kettle Slam unlocked - exit right!");
        Video.Print(12, 338, "A jump  X use  L/R swap  Start finish");
    }

    static void Main()
    {
        playerX = 80;
        playerY = FloorY - PlayerHeight;
        grounded = true;
        facing = 1;
        bossHealth = BossHealthMax;
        Synth.Play(Music.stage);
        SetWeapon(0);

        while (!finished)
        {
            frame++;
            if (Gamepad.IsPressed(Button.Start)) break;
            if (Gamepad.IsPressed(Button.L) || Gamepad.IsPressed(Button.R))
                SetWeapon(1 - weapon);
            UpdatePlayer();
            UpdateHazard();
            UpdateBoss();
            if (attackFrames > 0) attackFrames--;
            if (shockFrames > 0) shockFrames--;
            if (invincibleFrames > 0) invincibleFrames--;
            if (bossFlash > 0) bossFlash--;
            if (noticeFrames > 0) noticeFrames--;
            if (bossDefeated && playerX > 600) finished = true;
            Draw();
            Time.EndFrame();
        }

        bool musicPlaying = Synth.IsMusicPlaying();
        Synth.StopMusic();
        Video.ClearScreen(Color.Black);
        Console.WriteLine($"FERMATA slice: stones {BrokenCount()}/3 boss {bossHealth} hits {hits}");
        Console.WriteLine($"attacks {attackCount} slams {slams} weapon {weapon} unlocked {kettleUnlocked} music {musicPlaying}");
    }
}
