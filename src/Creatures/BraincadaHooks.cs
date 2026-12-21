using System;
using System.Collections.Generic;
using DevInterface;
using MonoMod.RuntimeDetour;
using UnityEngine;

namespace z490rwproj;

public static class BraincadaHooks
{
    public const string CreatureName = "Braincada";
    private static readonly Color IconColor = Color.white;

    private static CreatureTemplate.Type BraincadaType => BraincadaEnums.Braincada;
    private static Hook isCicadaHook;
    private static bool hooked;

    public static void Apply()
    {
        if (hooked) return;
        hooked = true;

        BraincadaEnums.RegisterValues();

        On.StaticWorld.InitCustomTemplates += StaticWorld_InitCustomTemplates;
        On.StaticWorld.InitStaticWorldRelationships += StaticWorld_InitStaticWorldRelationships;

        On.AbstractCreature.ctor += AbstractCreature_ctor;
        On.AbstractCreature.Realize += AbstractCreature_Realize;
        On.AbstractCreature.InitiateAI += AbstractCreature_InitiateAI;
        isCicadaHook = new Hook(
            typeof(CreatureTemplate).GetProperty(nameof(CreatureTemplate.IsCicada)).GetGetMethod(),
            (Func<Func<CreatureTemplate, bool>, CreatureTemplate, bool>)CreatureTemplate_get_IsCicada);

        On.WorldLoader.CreatureTypeFromString += WorldLoader_CreatureTypeFromString;

        On.DevInterface.RoomAttractivenessPanel.ctor += RoomAttractivenessPanel_ctor;
        On.DevInterface.MapPage.CreatureVis.CritString += CreatureVis_CritString;
        On.DevInterface.MapPage.CreatureVis.CritCol += CreatureVis_CritCol;

        On.CreatureSymbol.ColorOfCreature += CreatureSymbol_ColorOfCreature;
        On.CreatureSymbol.SpriteNameOfCreature += CreatureSymbol_SpriteNameOfCreature;

        On.MultiplayerUnlocks.SandboxItemUnlocked += MultiplayerUnlocks_SandboxItemUnlocked;
        On.Menu.SandboxSettingsInterface.DefaultKillScores += SandboxSettingsInterface_DefaultKillScores;

        if (!MultiplayerUnlocks.CreatureUnlockList.Contains(BraincadaEnums.BraincadaUnlock))
            MultiplayerUnlocks.CreatureUnlockList.Add(BraincadaEnums.BraincadaUnlock);
    }

    public static void Remove()
    {
        if (!hooked) return;
        hooked = false;

        On.StaticWorld.InitCustomTemplates -= StaticWorld_InitCustomTemplates;
        On.StaticWorld.InitStaticWorldRelationships -= StaticWorld_InitStaticWorldRelationships;

        On.AbstractCreature.ctor -= AbstractCreature_ctor;
        On.AbstractCreature.Realize -= AbstractCreature_Realize;
        On.AbstractCreature.InitiateAI -= AbstractCreature_InitiateAI;
        isCicadaHook?.Dispose();
        isCicadaHook = null;

        On.WorldLoader.CreatureTypeFromString -= WorldLoader_CreatureTypeFromString;

        On.DevInterface.RoomAttractivenessPanel.ctor -= RoomAttractivenessPanel_ctor;
        On.DevInterface.MapPage.CreatureVis.CritString -= CreatureVis_CritString;
        On.DevInterface.MapPage.CreatureVis.CritCol -= CreatureVis_CritCol;

        On.CreatureSymbol.ColorOfCreature -= CreatureSymbol_ColorOfCreature;
        On.CreatureSymbol.SpriteNameOfCreature -= CreatureSymbol_SpriteNameOfCreature;

        On.MultiplayerUnlocks.SandboxItemUnlocked -= MultiplayerUnlocks_SandboxItemUnlocked;
        On.Menu.SandboxSettingsInterface.DefaultKillScores -= SandboxSettingsInterface_DefaultKillScores;

        MultiplayerUnlocks.CreatureUnlockList.Remove(BraincadaEnums.BraincadaUnlock);

        BraincadaEnums.UnregisterValues();
    }

    private static void StaticWorld_InitCustomTemplates(On.StaticWorld.orig_InitCustomTemplates orig)
    {
        orig();

        if (BraincadaType.Index > -1)
            StaticWorld.creatureTemplates[BraincadaType.Index] = CreateTemplate();
    }

    private static CreatureTemplate CreateTemplate()
    {
        CreatureTemplate cicada = StaticWorld.GetCreatureTemplate(CreatureTemplate.Type.CicadaA);

        return new CreatureTemplate(BraincadaType, cicada, new List<TileTypeResistance>(), new List<TileConnectionResistance>(), cicada.defaultRelationship)
        {
            name = CreatureName
        };
    }

    private static void StaticWorld_InitStaticWorldRelationships(On.StaticWorld.orig_InitStaticWorldRelationships orig)
    {
        orig();
    }

    private static void AbstractCreature_ctor(On.AbstractCreature.orig_ctor orig, AbstractCreature self, World world,
        CreatureTemplate creatureTemplate, Creature realizedCreature, WorldCoordinate pos, EntityID ID)
    {
        orig(self, world, creatureTemplate, realizedCreature, pos, ID);

        if (creatureTemplate.type == BraincadaType)
            self.abstractAI = new CicadaAbstractAI(world, self) { denPosition = self.abstractAI.denPosition };
    }

    private static void AbstractCreature_Realize(On.AbstractCreature.orig_Realize orig, AbstractCreature self)
    {
        if (self.creatureTemplate.type != BraincadaType || self.realizedCreature != null || self.Room == null)
        {
            orig(self);
            return;
        }

        if (ModManager.MSC) self.CheckVoidseaArena();
        self.realizedCreature = new Braincada(self, self.world);
        if (ModManager.DLCShared) self.MSCRealizeCustom();
        self.InitiateAI();

        for (int i = 0; i < self.stuckObjects.Count; i++)
        {
            if (self.stuckObjects[i].A.realizedObject == null) self.stuckObjects[i].A.Realize();
            if (self.stuckObjects[i].B.realizedObject == null) self.stuckObjects[i].B.Realize();
        }
    }

    private static void AbstractCreature_InitiateAI(On.AbstractCreature.orig_InitiateAI orig, AbstractCreature self)
    {
        if (self.creatureTemplate.type == BraincadaType)
        {
            self.abstractAI.RealAI = new BraincadaAI(self, self.world);
            return;
        }

        orig(self);
    }

    private static bool CreatureTemplate_get_IsCicada(Func<CreatureTemplate, bool> orig, CreatureTemplate self)
    {
        return self.type == BraincadaType || orig(self);
    }

    private static CreatureTemplate.Type WorldLoader_CreatureTypeFromString(On.WorldLoader.orig_CreatureTypeFromString orig, string s)
    {
        if (s != null && string.Equals(s.Trim(), CreatureName, StringComparison.OrdinalIgnoreCase))
            return BraincadaType;

        return orig(s);
    }

    private static void RoomAttractivenessPanel_ctor(On.DevInterface.RoomAttractivenessPanel.orig_ctor orig, RoomAttractivenessPanel self,
        DevUI owner, World world, string IDstring, DevUINode parentNode, Vector2 pos, string title, MapPage mapPage)
    {
        orig(self, owner, world, IDstring, parentNode, pos, title, mapPage);

        AddToCategory(self, RoomAttractivenessPanel.Category.Flying);
        AddToCategory(self, RoomAttractivenessPanel.Category.LikesOutside);
    }

    private static void AddToCategory(RoomAttractivenessPanel panel, RoomAttractivenessPanel.Category category)
    {
        ref int[] creatures = ref panel.categories[category.Index];
        Array.Resize(ref creatures, creatures.Length + 1);
        creatures[creatures.Length - 1] = StaticWorld.GetCreatureTemplate(BraincadaType).index;
    }

    private static string CreatureVis_CritString(On.DevInterface.MapPage.CreatureVis.orig_CritString orig, AbstractCreature crit)
    {
        if (crit.creatureTemplate.type == BraincadaType) return "BRC";
        return orig(crit);
    }

    private static Color CreatureVis_CritCol(On.DevInterface.MapPage.CreatureVis.orig_CritCol orig, AbstractCreature crit)
    {
        if (crit.creatureTemplate.type == BraincadaType) return IconColor;
        return orig(crit);
    }

    private static Color CreatureSymbol_ColorOfCreature(On.CreatureSymbol.orig_ColorOfCreature orig, IconSymbol.IconSymbolData iconData)
    {
        if (iconData.critType == BraincadaType) return IconColor;
        return orig(iconData);
    }

    private static string CreatureSymbol_SpriteNameOfCreature(On.CreatureSymbol.orig_SpriteNameOfCreature orig, IconSymbol.IconSymbolData iconData)
    {
        if (iconData.critType == BraincadaType) return "Kill_Cicada";
        return orig(iconData);
    }

    private static bool MultiplayerUnlocks_SandboxItemUnlocked(On.MultiplayerUnlocks.orig_SandboxItemUnlocked orig, MultiplayerUnlocks self, MultiplayerUnlocks.SandboxUnlockID unlockID)
    {
        return unlockID == BraincadaEnums.BraincadaUnlock || orig(self, unlockID);
    }

    private static void SandboxSettingsInterface_DefaultKillScores(On.Menu.SandboxSettingsInterface.orig_DefaultKillScores orig, ref int[] killScores)
    {
        orig(ref killScores);

        int index = BraincadaEnums.BraincadaUnlock.Index;
        if (index >= 0 && index < killScores.Length)
            killScores[index] = 2;
    }
}
