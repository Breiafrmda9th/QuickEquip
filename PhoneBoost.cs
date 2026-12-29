using System;
using GTA;
using GTA.Math;
using GTA.Native;
using GTA.UI;

// Does nothing until it sees the phone. RecBoost stays as it was.
public class PhoneBoost : Script
{
    private static readonly string[] Phones = { "prop_npc_phone", "prop_npc_phone_02", "prop_phone_ing",
        "prop_amb_phone", "p_amb_phone_01", "prop_player_phone_01" };
    private bool phone;
    private int nextCheck;

    public PhoneBoost()
    {
        Tick += OnTick;
        Interval = 0;
    }

    private void OnTick(object sender, EventArgs e)
    {
        if (Game.GameTime >= nextCheck)
        {
            nextCheck = Game.GameTime + 1000;      // look once a second
            bool now = HoldingPhone(Game.Player.Character);
            if (now && !phone) Screen.ShowSubtitle("Phone mode on", 2000);
            phone = now;
        }
        if (!phone) return;

        Function.Call(Hash.SET_PED_DENSITY_MULTIPLIER_THIS_FRAME, 0f);
        Function.Call(Hash.SET_SCENARIO_PED_DENSITY_MULTIPLIER_THIS_FRAME, 0f, 0f);
        Function.Call(Hash.SET_VEHICLE_DENSITY_MULTIPLIER_THIS_FRAME, 0f);
        Function.Call(Hash.SET_RANDOM_VEHICLE_DENSITY_MULTIPLIER_THIS_FRAME, 0f);
        Function.Call((Hash)0xA76359FC80B2438E, 0.5f);   // detail distance
    }

    private static bool HoldingPhone(Ped me)
    {
        if (Function.Call<bool>(Hash.IS_PED_RUNNING_MOBILE_PHONE_TASK, me)) return true;
        Vector3 p = me.Position;
        foreach (string name in Phones)
        {
            int hash = Function.Call<int>(Hash.GET_HASH_KEY, name);
            int prop = Function.Call<int>(Hash.GET_CLOSEST_OBJECT_OF_TYPE, p.X, p.Y, p.Z, 1.5f, hash, false, false, false);
            if (prop != 0 && Function.Call<bool>(Hash.IS_ENTITY_ATTACHED_TO_ENTITY, prop, me)) return true;
        }
        return false;
    }
}
