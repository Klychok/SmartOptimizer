using System;

namespace SmartOptimizer.Services
{
    public static class ToastService
    {
        public static event Action<string, string, bool>? ToastRequested;

        public static void Show(string titleKey, string messageKey, bool isError = false)
        {
            ToastRequested?.Invoke(titleKey, messageKey, isError);
        }
    }
}