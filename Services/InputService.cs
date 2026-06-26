using System.Collections.Generic;
using System.Windows;
using System.Windows.Input;

namespace SurvivalArena.Services
{
    /// <summary>
    /// Klavye ve mouse girdi durumunu takip eder.
    /// </summary>
    public class InputService
    {
        private readonly HashSet<Key> _pressedKeys = new();
        public Point MousePosition { get; set; }
        public bool IsMouseDown { get; set; }

        public Dictionary<string, Key> Bindings { get; set; } = new()
        {
            { "Up", Key.W }, { "Down", Key.S }, { "Left", Key.A }, { "Right", Key.D },
            { "Dash", Key.LeftShift }, { "Fire", Key.Space }, { "Pause", Key.Escape }
        };

        public void KeyDown(Key key) => _pressedKeys.Add(key);
        public void KeyUp(Key key) => _pressedKeys.Remove(key);
        public bool IsKeyPressed(Key key) => _pressedKeys.Contains(key);
        public void ClearKeys() => _pressedKeys.Clear();

        public double GetHorizontalAxis()
        {
            double axis = 0;
            if (IsKeyPressed(Bindings["Left"])) axis -= 1;
            if (IsKeyPressed(Bindings["Right"])) axis += 1;
            return axis;
        }

        public double GetVerticalAxis()
        {
            double axis = 0;
            if (IsKeyPressed(Bindings["Up"])) axis -= 1;
            if (IsKeyPressed(Bindings["Down"])) axis += 1;
            return axis;
        }

        public bool IsDashPressed() => IsKeyPressed(Bindings["Dash"]);
        public bool IsPausePressed() => IsKeyPressed(Bindings["Pause"]);
        public bool IsFirePressed() => IsKeyPressed(Bindings["Fire"]);

        public void ClearAll() => _pressedKeys.Clear();
    }
}
