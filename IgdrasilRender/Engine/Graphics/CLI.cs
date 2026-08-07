using System.Runtime.InteropServices;

namespace IgdrasilEngine.Engine.Graphics;

/// <summary>
/// Управление консолью приложения
/// </summary>
public static partial class CLI
{
    /// <summary>
    /// Получает дескриптор окна консоли
    /// </summary>
    /// <returns>Дескриптор окна консоли</returns>
    [LibraryImport("kernel32.dll")]
    private static partial IntPtr GetConsoleWindow();

    /// <summary>
    /// Показывает или скрывает окно консоли
    /// </summary>
    /// <param name="hWnd">Дескриптор окна консоли</param>
    /// <param name="nCmdShow">Флаг показа окна</param>
    /// <returns>Успешность операции</returns>
    [LibraryImport("user32.dll")]
    [return: MarshalAs(UnmanagedType.Bool)]
    private static partial bool ShowWindow(IntPtr hWnd, int nCmdShow);
    
    /// <summary>
    /// Флаг скрытия окна консоли
    /// </summary>
    private const int SW_HIDE = 0;
    /// <summary>
    /// Флаг показа окна консоли
    /// </summary>
    private const int SW_SHOW = 5;

    /// <summary>
    /// Показывает окно консоли
    /// </summary>
    public static void Show()
    {
        var handle = GetConsoleWindow();
        ShowWindow(handle, SW_SHOW);
    }
    /// <summary>
    /// Скрывает окно консоли
    /// </summary>
    public static void Hide()
    {
        var handle = GetConsoleWindow();
        ShowWindow(handle, SW_HIDE);
    }
}