# FERMATA

*Fermata:  Out of  Tune*  is a  playful  pixel-art action-platformer  for
Vircon32, written in C# with `v32cs` and V32SYNTH.

## Current vertical slice

The  first playable  slice  contains one  Percussion  Clocktower room,  a
tuxedoed  stagehand,  jumping and  platforms,  a  swinging hazard,  three
brittle stones, and two weapons:

- **Tuning Fork** breaks a nearby stone with a short spark swipe.

- **Kettle Slam** breaks stones around the player with a floor shockwave;
  use it in the air for a fast downward slam.

Break all three stones and reach the right side to finish the room. Start
ends the slice and prints a summary.

## Controls

| Input | Action |
|---|---|
| Left / Right | Move |
| A | Jump |
| X | Use the equipped weapon |
| L or R | Swap weapon |
| Start | End the slice |

## Build

Use `v32cs` with `Synth.VolumeVoice` and a V32SYNTH player with per-voice
volume  support. The  accompanying toolchain  patches add  that API.  The
normal  Vircon32  cartridge  tools  (`v32cc`,  `v32as`,  `wav2vircon`  or
`MEDIAtoVIRCON`, and `packrom`) must be on `PATH`.

```sh
v32cs Fermata.cs -o obj/Fermata.vbin --rom-xml=obj/Fermata.xml
./Make.sh
```

The cartridge  is written  to `bin/Fermata.v32`.  The first  command also
writes `Make.sh` and `Make.bat`;  edit `Fermata.cs` and `stage.tone`, not
those generated files.

## Music-driven loadout

`stage.tone` is one looping arrangement,  not one arrangement per weapon.
Voices 1 and 2  carry the continuing bass and percussion.  Voice 3 is the
Tuning Fork  stem and voice 4  is the Kettle Slam  stem. Swapping weapons
calls `Synth.VolumeVoice` to mute one stem and unmute the other while the
song continues from its current position.

The graphics are drawn from small  rectangles for this slice, keeping the
prototype text-only and  easy to build. Later stages can  move to texture
regions and `Video.DrawTiles` without changing the audio model.

## Smoke test

After building the cartridge,  run `python3 tests/smoke.py` with `v32sim`
on `PATH`  (or set `V32SIM`). The  test completes the room  with scripted
input  and  checks  the  Start exit.  `FERMATA_CART`  names  a  different
cartridge path when needed.
