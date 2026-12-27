using System;
using BepInEx;
using BepInEx.Logging;
using BepInEx.Unity.IL2CPP;
using UnityEngine;

// Android (FusionCore, IL2CPP). No Harmony: patching fails there.
[BepInPlugin("fusion.aoc.__ID__", "__NAME__", "0.1.0")]
public class ModPlugin : BasePlugin {
    public static ManualLogSource L;
    public override void Load() {
        L = Log;
        AddComponent<ModBehaviour>();
        L.LogInfo("__NAME__ loaded");
    }
}

public class ModBehaviour : MonoBehaviour {
    public ModBehaviour(IntPtr ptr) : base(ptr) {}
    float next;
    bool failed;
    void Update() {
        if (Time.unscaledTime < next) return;
        next = Time.unscaledTime + 0.25f;
        try {
            // mod logic
        } catch (Exception e) {
            if (!failed) { failed = true; ModPlugin.L.LogError(e); }
        }
    }
}
