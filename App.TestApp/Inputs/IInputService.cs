using Core.Math.Vectors;

namespace App.TestApp.Inputs
{
    public enum EngineKey
    {
        W, S, A, D, Space, LeftControl, LeftShift, E, LMB, RMB, CMB
    }

    public interface IInputReader
    {
        bool IsKeyDown(EngineKey key);
        bool IsKeyPressed(EngineKey key);
        bool IsKeyReleased(EngineKey key);
        Vector3 GetMovementDirection();
        Vector2 GetMouseDelta();
        float GetScrollDelta();
    }

    public interface IInputWriter
    {
        void SetKeyState(EngineKey key, bool pressed);
        void AddMouseDelta(float dx, float dy);
        void AddScrollDelta(float delta);
    }

    public interface IInputService : IInputReader, IInputWriter
    {
        void Update();
    }
}