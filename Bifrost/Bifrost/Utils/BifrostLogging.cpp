#include "BifrostLogging.h"

namespace
{
    BF_LogCallback g_logCallback = nullptr;
    void* g_logUserData = nullptr;
}

extern "C"
{
    void bfSetLogCallback(BF_LogCallback callback, void* userData)
    {
        g_logCallback = callback;
        g_logUserData = userData;
    }

    void bfLogMessage(
        BF_LogLevel level,
        BF_StringView category,
        BF_StringView message,
        BF_StringView file,
        std::uint32_t line
    )
    {
        if (g_logCallback == nullptr)
        {
            return;
        }

        const BF_LogMessage logMessage
        {
            level,
            category,
            message,
            file,
            line
        };

        g_logCallback(&logMessage, g_logUserData);
    }

    void bfClearLogCallback()
    {
        g_logCallback = nullptr;
        g_logUserData = nullptr;
    }
}
