using UnityEngine;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

/// <summary>Klavye ve fare. Yeni Input System ile eski Input Manager'ın ikisinde de çalışır.</summary>
public static class Girdi
{
#if ENABLE_INPUT_SYSTEM
    static bool Basili(Key a, Key b) => Keyboard.current != null && (Keyboard.current[a].isPressed || Keyboard.current[b].isPressed);
    public static float Gaz => (Basili(Key.W, Key.UpArrow) ? 1 : 0) - (Basili(Key.S, Key.DownArrow) ? 1 : 0);
    public static float Dumen => (Basili(Key.D, Key.RightArrow) ? 1 : 0) - (Basili(Key.A, Key.LeftArrow) ? 1 : 0);
    public static bool Kapat => Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame;
    public static bool FareTiklandi => Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame;
    public static Vector2 FareKonumu => Mouse.current != null ? Mouse.current.position.ReadValue() : Vector2.zero;
#else
    static bool Basili(KeyCode a, KeyCode b) => Input.GetKey(a) || Input.GetKey(b);
    public static float Gaz => (Basili(KeyCode.W, KeyCode.UpArrow) ? 1 : 0) - (Basili(KeyCode.S, KeyCode.DownArrow) ? 1 : 0);
    public static float Dumen => (Basili(KeyCode.D, KeyCode.RightArrow) ? 1 : 0) - (Basili(KeyCode.A, KeyCode.LeftArrow) ? 1 : 0);
    public static bool Kapat => Input.GetKeyDown(KeyCode.Escape);
    public static bool FareTiklandi => Input.GetMouseButtonDown(0);
    public static Vector2 FareKonumu => Input.mousePosition;
#endif
}
