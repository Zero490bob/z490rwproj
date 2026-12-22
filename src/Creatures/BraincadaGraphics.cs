using UnityEngine;
using RWCustom;

namespace z490rwproj;

public class BraincadaGraphics : CicadaGraphics
{
    const float SawLenght = 16.5f;
    readonly GenericBodyPart[] saws = new GenericBodyPart[2];
    readonly Vector2[] elbows = new Vector2[2];

    public BraincadaGraphics(PhysicalObject ow) : base(ow)
    {
        int first = bodyParts.Length;
        System.Array.Resize(ref bodyParts, first + 2);
        
        for (int side = 0; side < 2; side++)
        {
            saws[side] = new GenericBodyPart(this, 1f, 0.7f, 0.9f, cicada.mainBodyChunk);
            bodyParts[first + side] = saws[side];
        }
    }

    public override void Update()
    {
        base.Update();

        BodyChunk head = cicada.mainBodyChunk;
        Vector2 forward = Custom.DirVec(cicada.bodyChunks[1].pos, head.pos);
        Vector2 right = -Custom.PerpendicularVector(forward);

        for (int side = 0; side < 2; side++)
        {
            GenericBodyPart saw = saws[side];
            Vector2 elbow = head.pos + elbows[side];
            saw.Update();

            if (cicada.Consious)
            {
                saw.vel += (elbow + forward * SawLenght - saw.pos) * 0.12f;
            }
            else
            {
                saw.vel.y -= 0.6f;
            }

            saw.vel += right * (side == 0 ? 0.2f : -0.2f);
            saw.ConnectToPoint(elbow, SawLenght, !cicada.Consious, 0f, head.vel, 0.3f, 0f);
        }

    }

    int ArmSprite(int side) => TotalSprites + side * 2;
    int SawSprite(int side) => TotalSprites + side * 2 + 1;

    public override void InitiateSprites(RoomCamera.SpriteLeaser sLeaser, RoomCamera rCam)
    {
        base.InitiateSprites(sLeaser, rCam);

        System.Array.Resize(ref sLeaser.sprites, TotalSprites + 4);
        for (int side = 0; side < 2; side++)
        {
            sLeaser.sprites[ArmSprite(side)] = new FSprite("BraincadaArm");
            sLeaser.sprites[SawSprite(side)] = new FSprite("BraincadaSaw");
        }
        AddToContainer(sLeaser, rCam, null);
    }

    public override void DrawSprites(RoomCamera.SpriteLeaser sLeaser, RoomCamera rCam, float timeStacker, Vector2 camPos)
    {
        base.DrawSprites(sLeaser, rCam, timeStacker, camPos);
        if (culled) return;

        FSprite eyes = sLeaser.sprites[EyesASprite]; // is this even the right eye i replaced idfk
        eyes.element = Futile.atlasManager.GetElementWithName(eyes.element.name.Replace("Cicada", "Braincada"));

        sLeaser.sprites[EyesBSprite].isVisible = false;

        Vector2 front = Vector2.Lerp(cicada.bodyChunks[0].lastPos, cicada.bodyChunks[0].pos, timeStacker);
        Vector2 back = Vector2.Lerp(cicada.bodyChunks[1].lastPos, cicada.bodyChunks[1].pos, timeStacker);
        Vector2 forward = Custom.DirVec(back, front);
        Vector2 right = -Custom.PerpendicularVector(forward);

        Vector2 turn = Vector3.Slerp(lastZRotation, zRotation, timeStacker);

        for (int side = 0; side < 2; side++)
        {
            float sign = side == 0 ? 1 : -1;
            float facing = Mathf.Abs(turn.y);
            float outward = sign * facing + turn.x;
            float flip = outward < 0f ? -1f : 1f;

            Vector2 shoulder = (front + back) / 2f + lookDir + forward * 9f + right * sign * 7f * (0.2f + 0.8f * facing);
            Vector2 armDir = (right * outward + forward * 0.6f * Mathf.Abs(turn.x)).normalized;
            Vector2 elbow = shoulder + armDir * 7f;

            PlacePart(sLeaser.sprites[ArmSprite(side)], shoulder, elbow, flip, camPos);
            elbows[side] = elbow - front;
            Vector2 sawTip = Vector2.Lerp(saws[side].lastPos, saws[side].pos, timeStacker);
            PlacePart(sLeaser.sprites[SawSprite(side)], elbow, sawTip, flip, camPos);
        }

    }

    static void PlacePart(FSprite sprite, Vector2 from, Vector2 to, float flip, Vector2 camPos)
    {
        sprite.SetPosition(from - camPos);
        sprite.anchorY = 2.5f / sprite.element.sourcePixelSize.y;
        sprite.rotation = Custom.AimFromOneVectorToAnother(from, to);
        sprite.scaleX = flip;
    }

    public override void AddToContainer(RoomCamera.SpriteLeaser sLeaser, RoomCamera rCam, FContainer newContatiner)
    {
        base.AddToContainer(sLeaser, rCam, newContatiner);

        FSprite head = sLeaser.sprites[HeadSprite];
        for (int i = TotalSprites; i < sLeaser.sprites.Length; i++)
        {
            head.container.AddChild(sLeaser.sprites[i]);
            sLeaser.sprites[i].MoveBehindOtherNode(head); // moves the arm sprite below the head layering wise
        }
    }

    public override void ApplyPalette(RoomCamera.SpriteLeaser sLeaser, RoomCamera rCam, RoomPalette palette)
    {
        base.ApplyPalette(sLeaser, rCam, palette);
        eyeColor = iVars.color.rgb;

        for (int side = 0; side < 2; side++)
        {
            sLeaser.sprites[ArmSprite(side)].color = sLeaser.sprites[HeadSprite].color;
            sLeaser.sprites[SawSprite(side)].color = shieldColor;
        }
    }
}
