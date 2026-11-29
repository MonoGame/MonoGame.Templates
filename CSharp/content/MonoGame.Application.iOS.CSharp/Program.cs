using System;
using Foundation;
using UIKit;

namespace MGNamespace
{
    [Register("AppDelegate")]
    class Program : UIApplicationDelegate
    {
        private static Game1 game;

        internal static void RunGame(Action<UIWindow> attachWindow)
        {
            bool firstRun = game == null;
            if (firstRun)
                game = new Game1();

            attachWindow(game.Services.GetService<UIWindow>());

            if (firstRun)
                game.Run();
        }

        /// <summary>
        /// The main entry point for the application.
        /// </summary>
        static void Main(string[] args)
        {
            UIApplication.Main(args, null, typeof(Program));
        }
    }

    /// <summary>
    /// Starts the game once the window scene connects. Named in Info.plist's scene manifest,
    /// which apps built with the iOS 27 SDK or later must have.
    /// </summary>
    [Register("SceneDelegate")]
    internal class SceneDelegate : UIResponder, IUIWindowSceneDelegate
    {
        [Export("window")]
        public UIWindow Window { get; set; }

        [Export("scene:willConnectToSession:options:")]
        public void WillConnect(UIScene scene, UISceneSession session, UISceneConnectionOptions connectionOptions)
        {
            if (scene is not UIWindowScene windowScene)
                return;

            // MonoGame creates its window without a scene, and a window without one is never shown.
            Program.RunGame(window =>
            {
                window.WindowScene = windowScene;
                Window = window;
            });
        }
    }
}
