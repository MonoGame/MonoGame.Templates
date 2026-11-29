using ___SafeGameName___.Core;
using System;
using Foundation;
using UIKit;

namespace ___SafeGameName___.iOS
{
    [Register("AppDelegate")]
    internal class Program : UIApplicationDelegate
    {
        private static ___SafeGameName___Game _game;

        /// <summary>
        /// Initializes and starts the game by creating an instance of the 
        /// Game class and invoking its Run method.
        /// </summary>
        internal static void RunGame(Action<UIWindow> attachWindow)
        {
            bool firstRun = _game == null;
            if (firstRun)
                _game = new ___SafeGameName___Game();

            attachWindow(_game.Services.GetService<UIWindow>());

            if (firstRun)
                _game.Run();
        }

        /// <summary>
        /// The main entry point for the application. 
        /// This sets up the application and specifies the UIApplicationDelegate 
        /// class to handle application lifecycle events.
        /// </summary>
        /// <param name="args">Command-line arguments passed to the application.</param>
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