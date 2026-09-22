using Core.Math.Utilities;
using Core.Math.Vectors;

namespace App.TestApp.Inputs
{
    public class InputService(float smoothWeight = 0.25f) : IInputService
    {
        private readonly bool[] rawKeys = new bool[Enum.GetNames<EngineKey>().Length];
        private readonly bool[] processedKeys = new bool[Enum.GetNames<EngineKey>().Length];
        private readonly bool[] previousKeys = new bool[Enum.GetNames<EngineKey>().Length];

        private Vector2 accumulatedRawMouse;
        private Vector2 currentSmoothMouse;
        private Vector2 finalMouse;

        private float accumulatedRawScroll;
        private float currentSmoothScroll;
        private float finalScroll;

        private readonly object @lock = new();

        public void Update()
        {
            lock (@lock)
            {
                Array.Copy(processedKeys, previousKeys, processedKeys.Length);
                Array.Copy(rawKeys, processedKeys, rawKeys.Length);

                currentSmoothMouse = new Vector2(
                    MathUtils.Lerp(currentSmoothMouse.X, accumulatedRawMouse.X, smoothWeight),
                    MathUtils.Lerp(currentSmoothMouse.Y, accumulatedRawMouse.Y, smoothWeight));

                finalMouse = currentSmoothMouse;
                accumulatedRawMouse = Vector2.Zero;

                if (currentSmoothMouse.LengthSquared() < MathUtils.Epsilon)
                    currentSmoothMouse = Vector2.Zero;

                currentSmoothScroll = MathUtils.Lerp(currentSmoothScroll, accumulatedRawScroll, smoothWeight);
                finalScroll = currentSmoothScroll;
                accumulatedRawScroll = 0;

                if (MathUtils.Abs(currentSmoothScroll) < MathUtils.Epsilon)
                    currentSmoothScroll = 0;
            }
        }

        public bool IsKeyDown(EngineKey key) => processedKeys[(int)key];
        public bool IsKeyPressed(EngineKey key) => processedKeys[(int)key] && !previousKeys[(int)key];
        public bool IsKeyReleased(EngineKey key) => !processedKeys[(int)key] && previousKeys[(int)key];
        public Vector3 GetMovementDirection()
        {
            Vector3 direction = Vector3.Zero;

            if (IsKeyDown(EngineKey.W)) 
                direction += new Vector3(0, 0, 1);  // Вперёд по Z

            if (IsKeyDown(EngineKey.S)) 
                direction += new Vector3(0, 0, -1); // Назад по Z

            if (IsKeyDown(EngineKey.D)) 
                direction += new Vector3(1, 0, 0);  // Вправо по X

            if (IsKeyDown(EngineKey.A)) 
                direction += new Vector3(-1, 0, 0); // Влево по X

            if (IsKeyDown(EngineKey.Space)) 
                direction += new Vector3(0, 1, 0);

            if (IsKeyDown(EngineKey.LeftControl)) 
                direction += new Vector3(0, -1, 0);

            if (direction.LengthSquared() > 0) 
                direction = direction.Normalized();

            return direction;
        }
        public Vector2 GetMouseDelta() => finalMouse;
        public float GetScrollDelta() => finalScroll;

        public void SetKeyState(EngineKey key, bool pressed)
        {
            lock (@lock) 
            { 
                rawKeys[(int)key] = pressed; 
            }
        }
        public void AddMouseDelta(float dx, float dy)
        {
            lock (@lock)
            {
                accumulatedRawMouse += new Vector2(dx, dy);
            }
        }
        public void AddScrollDelta(float delta)
        {
            lock (@lock) 
            { 
                accumulatedRawScroll += delta; 
            }
        }
    }
}