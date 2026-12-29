using System;
using System.Collections.Generic;
using GTA;
using GTA.Native;

// No weapon wheel: tap the weapon button for the next gun, a small box shows it
public class QuickEquip : Script
{
    private readonly List<WeaponHash> owned = new List<WeaponHash>();
    private int showUntil;
    private string name = "", ammo = "";

    public QuickEquip()
    {
        Tick += OnTick;
        Interval = 0;
    }

    private void OnTick(object sender, EventArgs e)
    {
        Ped me = Game.Player.Character;
        if (me == null || !me.Exists() || me.IsDead) return;

        Function.Call(Hash.DISABLE_CONTROL_ACTION, 0, 37, true);      // weapon wheel
        Function.Call(Hash.HIDE_HUD_COMPONENT_THIS_FRAME, 19);

        if (Function.Call<bool>(Hash.IS_DISABLED_CONTROL_JUST_PRESSED, 0, 37)) Next(me);
        if (Game.GameTime < showUntil) Box();
    }

    private void Next(Ped me)
    {
        owned.Clear();
        owned.Add(WeaponHash.Unarmed);
        foreach (WeaponHash w in Enum.GetValues(typeof(WeaponHash)))
            if (w != WeaponHash.Unarmed && !owned.Contains(w) &&
                Function.Call<bool>(Hash.HAS_PED_GOT_WEAPON, me.Handle, (uint)w, false))
                owned.Add(w);

        WeaponHash gun = owned[(owned.IndexOf(me.Weapons.Current.Hash) + 1) % owned.Count];
        me.Weapons.Select(gun);

        name = gun == WeaponHash.Unarmed ? "FISTS" : gun.ToString().ToUpper();
        int count = Function.Call<int>(Hash.GET_AMMO_IN_PED_WEAPON, me.Handle, (uint)gun);
        ammo = gun == WeaponHash.Unarmed ? "" : "x" + count;
        showUntil = Game.GameTime + 1800;
    }

    private void Box()
    {
        Function.Call(Hash.DRAW_RECT, 0.5f, 0.86f, 0.11f, 0.075f, 18, 18, 22, 200);
        Function.Call(Hash.DRAW_RECT, 0.5f, 0.896f, 0.11f, 0.004f, 90, 210, 140, 255);
        Text(name, 0.83f, 0.34f);
        Text(ammo, 0.862f, 0.28f);
    }

    private static void Text(string text, float y, float scale)
    {
        Function.Call(Hash.SET_TEXT_FONT, 4);
        Function.Call(Hash.SET_TEXT_SCALE, scale, scale);
        Function.Call(Hash.SET_TEXT_COLOUR, 255, 255, 255, 255);
        Function.Call(Hash.SET_TEXT_CENTRE, true);
        Function.Call(Hash.BEGIN_TEXT_COMMAND_DISPLAY_TEXT, "STRING");
        Function.Call(Hash.ADD_TEXT_COMPONENT_SUBSTRING_PLAYER_NAME, text);
        Function.Call(Hash.END_TEXT_COMMAND_DISPLAY_TEXT, 0.5f, y);
    }
}
