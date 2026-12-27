using System;
using BepInEx;
using BepInEx.Logging;
using UnityEngine;

// PC (Steam, Mono, BepInEx 5)
[BepInPlugin("fusion.aoc.__ID__", "__NAME__", "0.1.0")]
public class ModPlugin : BaseUnityPlugin {
    public static ManualLogSource L;
    void Awake() {
        L = Logger;
        var go = new GameObject("__ID__");
        DontDestroyOnLoad(go);
        go.hideFlags = HideFlags.HideAndDontSave;
        go.AddComponent<ModBehaviour>();
        L.LogInfo("__NAME__ loaded");
    }
}

public class ModBehaviour : MonoBehaviour {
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
