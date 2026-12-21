
#if DEBUG
using King_Eik.WinFormsInspector;
#endif

using System;
using System.Windows.Forms;

namespace WinFormsInspectorTestApp;

internal static class Program
{
    /// <summary>
    ///  The main entry point for the application.
    /// </summary>
    [STAThread]
    private static void Main()
    {
        // To customize application configuration such as set high DPI settings or default font,
        // see https://aka.ms/applicationconfiguration.
        ApplicationConfiguration.Initialize();

#if DEBUG
        UiInspector.Attach();
#endif

        Application.Run(new MainForm());
    }
}