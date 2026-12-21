namespace z490rwproj;

public class Braincada : Cicada
{
    // t = ws f = bs
    public Braincada(AbstractCreature abstractCreature, World world) : base(abstractCreature, world, gender: true)
    {
    }

    public override void InitiateGraphicsModule()
    {
        if (graphicsModule == null)
            graphicsModule = new BraincadaGraphics(this);
    }
}
