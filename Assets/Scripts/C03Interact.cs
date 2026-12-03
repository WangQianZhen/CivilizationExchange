using UnityEngine.InputSystem;
namespace CivilizationExchange
{
    public static class C03Interact
    {
        public static bool Pressed()=>Keyboard.current!=null && Keyboard.current.eKey.wasPressedThisFrame;
    }
}
