namespace z490rwproj;

public static class BraincadaEnums
{
    public static CreatureTemplate.Type Braincada;
    public static MultiplayerUnlocks.SandboxUnlockID BraincadaUnlock;

    public static void RegisterValues()
    {
        Braincada ??= new CreatureTemplate.Type(BraincadaHooks.CreatureName, true);
        BraincadaUnlock ??= new MultiplayerUnlocks.SandboxUnlockID(BraincadaHooks.CreatureName, true);
    }

    public static void UnregisterValues()
    {
        Braincada?.Unregister();
        Braincada = null;
        BraincadaUnlock?.Unregister();
        BraincadaUnlock = null;
    }
}
