using ___SafeGameName___.Core;
using System;
using UIKit;

namespace ___SafeGameName___.iOS
{
    internal class Program : UIResponder, IUIApplicationDelegate, IUIWindowSceneDelegate
    {
        private static ___SafeGameName___Game _game;

        static void Main(string[] args)
        {
            UIApplication.Main(args, null, typeof(Program));
        }

        public UISceneConfiguration GetConfiguration(UIApplication application, UISceneSession connectingSceneSession, UISceneConnectionOptions options)
        {
            var configuration = new UISceneConfiguration("Default Configuration", connectingSceneSession.Role);
            configuration.DelegateType = typeof(Program);
            return configuration;
        }

        public void WillConnect(UIScene scene, UISceneSession session, UISceneConnectionOptions connectionOptions)
        {
            if (scene is not UIWindowScene windowScene)
                return;

            bool firstRun = _game == null;
            if (firstRun)
                _game = new ___SafeGameName___Game();

            _game.Services.GetService<UIWindow>().WindowScene = windowScene;

            if (firstRun)
                _game.Run();
        }
    }
}