using System;
using GTA;
using GTA.Native;

// Light trim all the time, heavy trim while the phone is out or FPS is low
public class RecBoost : Script
{
    private int heavyUntil;

    public RecBoost()
    {
        Tick += OnTick;
        Interval = 0;
    }

    private void OnTick(object sender, EventArgs e)
    {
        bool phone = Function.Call<bool>(Hash.IS_PED_RUNNING_MOBILE_PHONE_TASK, Game.Player.Character);
        // stays heavy for 10 s so it doesn't flip back and forth
        if (phone || Game.FPS < 22f) heavyUntil = Game.GameTime + 10000;
        bool heavy = Game.GameTime < heavyUntil;

        float people = heavy ? 0.05f : 0.3f;
        float cars = heavy ? 0.05f : 0.3f;
        float detail = heavy ? 0.45f : 0.7f;

        Function.Call(Hash.SET_PED_DENSITY_MULTIPLIER_THIS_FRAME, people);
        Function.Call(Hash.SET_SCENARIO_PED_DENSITY_MULTIPLIER_THIS_FRAME, people, people);
        Function.Call(Hash.SET_VEHICLE_DENSITY_MULTIPLIER_THIS_FRAME, cars);
        Function.Call(Hash.SET_RANDOM_VEHICLE_DENSITY_MULTIPLIER_THIS_FRAME, cars);
        Function.Call(Hash.SET_PARKED_VEHICLE_DENSITY_MULTIPLIER_THIS_FRAME, cars);
        Function.Call((Hash)0xA76359FC80B2438E, detail);   // detail distance
    }
}
