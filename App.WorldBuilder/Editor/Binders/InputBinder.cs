using App.WorldEditor.Editor.Adapters;
using App.WorldEditor.Editor.Controllers;
using App.WorldEditor.Inputs;

namespace App.WorldEditor.Editor.Binders
{
    public class InputBinder : IControlBinder
    {
        private readonly InputService inputService;
        private readonly PreviewController previewController;

        public InputBinder(InputService inputService, PreviewController previewController)
        {
            this.inputService = inputService ?? throw new ArgumentNullException(nameof(inputService));
            this.previewController = previewController ?? throw new ArgumentNullException(nameof(previewController));
        }

        public void BindAll()
        {
            previewController.KeyStateChanged += OnKeyStateChanged;
            previewController.MouseMoved += OnAddMouseDelta;
            previewController.MouseScrolled += OnAddScrollDelta;
            previewController.MouseButtonChanged += OnMouseButtonChanged;
        }

        private void OnKeyStateChanged(Keys key, bool pressed)
        {
            var engineKey = FormKeysAdapter.MapKey(key);
            if (engineKey != null)
                inputService.SetKeyState(engineKey.Value, pressed);
        }

        private void OnMouseButtonChanged(MouseButtons button, bool pressed)
        {
            var engineButton = FormKeysAdapter.MapMouseButton(button);
            if (engineButton != null)
                inputService.SetKeyState(engineButton.Value, pressed);
        }

        private void OnAddMouseDelta(float dx, float dy)
        {
            inputService.AddMouseDelta(dx, dy);
        }

        private void OnAddScrollDelta(float delta)
        {
            inputService.AddScrollDelta(delta);
        }
    }
}