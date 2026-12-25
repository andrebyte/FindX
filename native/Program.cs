using System;
using System.Windows;

namespace FindXNative
{
    public class FindXApp : Application
    {
        [STAThread]
        public static void Main()
        {
            FindXApp app = new FindXApp();
            app.Run(new FindXWindow());
        }
    }
}
