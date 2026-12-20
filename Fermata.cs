#title "Fermata: Out of Tune"
#version "0.1"
#saveid "fermata"
#tone Music "stage.tone"
using System;
using Vircon32;

static class Program
{
    const int PlayerWidth = 20;
    const int PlayerHeight = 28;
    const int FloorY = 312;

    static readonly int[] StoneX = { 270, 340, 410 };
    static readonly bool[] Broken = { false, false, false };

    static int playerX;
    static float playerY;
    static float velocityY;
    static bool grounded;
    static bool slamming;
    static int facing;
    static int weapon;
    static int attackFrames;
    static int shockFrames;
    static int hits;
    static int frame;
    static bool finished;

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
        BreakNear(playerX + PlayerWidth / 2, 96);
        Synth.Sfx(Music.hit);
    }

    static void UseWeapon()
    {
        if (weapon == 0)
        {
            attackFrames = 12;
            BreakNear(playerX + PlayerWidth / 2 + facing * 28, 42);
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

    static void UpdateHazard()
    {
        int phase = frame % 120;
        int rise = phase < 60 ? phase : 120 - phase;
        int hazardY = 150 + rise;
        if (playerX + PlayerWidth > 460 && playerX < 484 &&
            playerY + PlayerHeight > hazardY && playerY < hazardY + 24)
        {
            hits++;
            playerX = 80;
            playerY = FloorY - PlayerHeight;
            velocityY = 0.0f;
            grounded = true;
            slamming = false;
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

        if (shockFrames > 0)
        {
            int radius = (18 - shockFrames) * 8;
            Video.FillRect(playerX + 10 - radius, FloorY - 5, radius * 2, 5, Color.Orange);
        }
        DrawPlayer();

        Video.Print(12, 10, $"Stones {BrokenCount()}/3  Hits {hits}");
        if (weapon == 0)
            Video.Print(12, 30, "Tuning Fork");
        else
            Video.Print(12, 30, "Kettle Slam");
        Video.Print(12, 338, "A jump  X use  L/R swap  Start finish");
    }

    static void Main()
    {
        playerX = 80;
        playerY = FloorY - PlayerHeight;
        grounded = true;
        facing = 1;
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
            if (attackFrames > 0) attackFrames--;
            if (shockFrames > 0) shockFrames--;
            if (BrokenCount() == StoneX.Length && playerX > 560) finished = true;
            Draw();
            Time.EndFrame();
        }

        bool musicPlaying = Synth.IsMusicPlaying();
        Synth.StopMusic();
        Video.ClearScreen(Color.Black);
        Console.WriteLine($"FERMATA slice: stones {BrokenCount()}/3 hits {hits} weapon {weapon} music {musicPlaying}");
    }
}
