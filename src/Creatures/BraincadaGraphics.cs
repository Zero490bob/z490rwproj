using UnityEngine;

namespace z490rwproj;

public class BraincadaGraphics : CicadaGraphics
{
    public BraincadaGraphics(PhysicalObject ow) : base(ow)
    {       
    }

    public override void DrawSprites(RoomCamera.SpriteLeaser sLeaser, RoomCamera rCam, float timeStacker, Vector2 camPos)
    {
        base.DrawSprites(sLeaser, rCam, timeStacker, camPos);
        if (culled) return;

        FSprite eyes = sLeaser.sprites[EyesASprite]; // is this even the right eye i replaced idfk
        eyes.element = Futile.atlasManager.GetElementWithName(eyes.element.name.Replace("Cicada", "Braincada"));

        sLeaser.sprites[EyesBSprite].isVisible = false;
    }

    public override void ApplyPalette(RoomCamera.SpriteLeaser sLeaser, RoomCamera rCam, RoomPalette palette)
    {
        base.ApplyPalette(sLeaser, rCam, palette);
        eyeColor = iVars.color.rgb;
    }
}
