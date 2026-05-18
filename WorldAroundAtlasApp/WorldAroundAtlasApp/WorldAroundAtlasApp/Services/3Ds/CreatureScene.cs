using System;
using System.Collections.Generic;
using System.Numerics;
using System.Text;
using Urho;
using WorldAroundAtlasApp.Services._3Ds;
using Xamarin.Forms.PlatformConfiguration;
using static Xamarin.Essentials.Permissions;
using Camera = Urho.Camera;
using Quaternion = Urho.Quaternion;
using Vector3 = Urho.Vector3;

namespace WorldAroundAtlasApp.Services._3Ds
{
    public class CreatureScene : Urho.Application
    {
        Scene scene;
        Node modelNode;
        string modelUrl;

        public CreatureScene(ApplicationOptions options) : base(options) { }

        // Метод для передачи ссылки на модель
        public void SetModelUrl(string url) => modelUrl = url;

        protected override async void Start()
        {
            // 1. Создаем сцену и камеру
            scene = new Scene();
            scene.CreateComponent<Octree>();

            var cameraNode = scene.CreateChild("Camera");
            var camera = cameraNode.CreateComponent<Camera>();
            cameraNode.Position = new Vector3(0, 2, -5);
            cameraNode.LookAt(Vector3.Zero, Vector3.Zero);

            // 2. Свет
            var lightNode = scene.CreateChild("Light");
            lightNode.CreateComponent<Light>().LightType = LightType.Directional;
            lightNode.Rotation = new Quaternion(45, 45, 0);

            // 3. Загрузка модели
            modelNode = scene.CreateChild("Creature");
            var model = modelNode.CreateComponent<StaticModel>();

            // В UrhoSharp модели должны быть в формате .mdl
            // Если у вас ссылка на кастомный файл, его нужно предварительно скачать
            model.Model = ResourceCache.GetModel("Models/Creature.mdl");

            // 4. Запуск вьюпорта
            Renderer.SetViewport(0, new Viewport(Context, scene, camera, null));
        }
    }
}
