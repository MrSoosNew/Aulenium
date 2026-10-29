using App.WorldEditor.Editor.Controllers;
using App.WorldEditor.Editor.Modules;

namespace App.WorldEditor.Editor.Binders
{
    public class PrimitiveBinder : IControlBinder
    {
        private readonly PrimitiveModule primitiveModule;
        private readonly PrimitivesController primitivesController;

        public event Action? EntityCreated;

        public PrimitiveBinder(
            PrimitiveModule primitiveModule,
            PrimitivesController primitivesController)
        {
            this.primitiveModule = primitiveModule ?? throw new ArgumentNullException(nameof(primitiveModule));
            this.primitivesController = primitivesController ?? throw new ArgumentNullException(nameof(primitivesController));
        }

        public void BindAll()
        {
            SetupPanel();
        }

        private void SetupPanel()
        {
            primitivesController.Clear();

            primitivesController.AddGroup("Примитивы");
            primitivesController.RegisterButton("cube", "Куб", OnCreateCube);
            primitivesController.RegisterButton("sphere", "Сфера", OnCreateSphere);
            primitivesController.RegisterButton("plane", "Плоскость", OnCreatePlane);

            primitivesController.AddSeparator();

            primitivesController.AddGroup("Освещение");
            primitivesController.RegisterButton("dir_light", "Направленный свет", OnCreateDirectionalLight);
            primitivesController.RegisterButton("spot_light", "Прожектор", OnCreateSpotLight);
            primitivesController.RegisterButton("point_light", "Точечный свет", OnCreatePointLight);
            primitivesController.RegisterButton("ambient_light", "Рассеянный свет", OnCreateAmbientLight);

            primitivesController.AddSeparator();

            primitivesController.AddGroup("Камеры");
            primitivesController.RegisterButton("camera", "Камера", OnCreateCamera);
            primitivesController.RegisterButton("active_camera", "Активная камера", OnCreateActiveCamera);

            primitivesController.AddGroup("Фон");
            primitivesController.RegisterButton("gradient", "Градиентный фон", OnCreateGradientBackground);
            primitivesController.RegisterButton("panorama", "Панорамный фон", OnCreatePanoramaBackground);
        }

        private void OnCreateCube()
        {
            if (primitiveModule.CreateCube() != null)
                EntityCreated?.Invoke();
        }

        private void OnCreateSphere()
        {
            if (primitiveModule.CreateSphere() != null)
                EntityCreated?.Invoke();
        }

        private void OnCreatePlane()
        {
            if (primitiveModule.CreatePlane() != null)
                EntityCreated?.Invoke();
        }

        private void OnCreateDirectionalLight()
        {
            if (primitiveModule.CreateDirectionalLight() != null)
                EntityCreated?.Invoke();
        }

        private void OnCreateSpotLight()
        {
            if (primitiveModule.CreateSpotLight() != null)
                EntityCreated?.Invoke();
        }

        private void OnCreatePointLight()
        {
            if (primitiveModule.CreatePointLight() != null)
                EntityCreated?.Invoke();
        }

        private void OnCreateAmbientLight()
        {
            if (primitiveModule.CreateAmbientLight() != null)
                EntityCreated?.Invoke();
        }

        private void OnCreateCamera()
        {
            if (primitiveModule.CreateCamera() != null)
                EntityCreated?.Invoke();
        }

        private void OnCreateActiveCamera()
        {
            if (primitiveModule.CreateActiveCamera() != null)
                EntityCreated?.Invoke();
        }

        private void OnCreateGradientBackground()
        {
            if (primitiveModule.CreateGradientBackground() != null)
                EntityCreated?.Invoke();
        }

        private void OnCreatePanoramaBackground()
        {
            if (primitiveModule.CreatePanoramaBackground() != null)
                EntityCreated?.Invoke();
        }
    }
}