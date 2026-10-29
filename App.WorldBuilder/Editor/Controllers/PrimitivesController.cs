using App.WorldEditor.Editor.Views;

namespace App.WorldEditor.Editor.Controllers
{
    public class PrimitivesController
    {
        private readonly IPrimitivesView view;

        public PrimitivesController(IPrimitivesView view)
        {
            this.view = view;
        }

        public void Show() => view.Show();
        public void Hide() => view.Hide();
        public bool IsVisible => view.IsVisible;

        public void Toggle()
        {
            if (IsVisible)
                Hide();
            else
                Show();
        }

        public void RegisterButton(string id, string text, Action onClick)
        {
            view.ButtonClicked += clickedId =>
            {
                if (clickedId == id)
                    onClick();
            };
            view.AddButton(id, text);
        }

        public void AddGroup(string name)
        {
            view.AddGroup(name);
        }

        public void AddSeparator()
        {
            view.AddSeparator();
        }

        public void Clear()
        {
            view.Clear();
        }
    }
}