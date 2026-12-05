#pragma once

#include <cstdint>

#ifdef _WIN32
    #ifdef BIFROST_EXPORTS
        #define BF_API __declspec(dllexport)
    #else
        #define BF_API __declspec(dllimport)
    #endif
#else
    #define BF_API __attribute__((visibility("default")))
#endif

extern "C"
{
    enum BF_LogLevel : std::uint32_t
    {
        BF_LOG_TRACE = 0,
        BF_LOG_DEBUG = 1,
        BF_LOG_INFO = 2,
        BF_LOG_WARNING = 3,
        BF_LOG_ERROR = 4,
        BF_LOG_CRITICAL = 5
    };

    struct BF_StringView
    {
        const char* data;
        std::uint64_t length;
    };

    struct BF_LogMessage
    {
        BF_LogLevel level;

        BF_StringView category;
        BF_StringView message;

        BF_StringView file;
        std::uint32_t line;
    };

    using BF_LogCallback = void(*)(
        const BF_LogMessage* message,
        void* userData
    );

    BF_API void bfSetLogCallback(
        BF_LogCallback callback,
        void* userData
    );

    BF_API void bfLogMessage(
        BF_LogLevel level,
        BF_StringView category,
        BF_StringView message,
        BF_StringView file,
        std::uint32_t line
    );

    BF_API void bfClearLogCallback();
}

#ifdef __cplusplus
inline BF_StringView bfMakeStringView(const char* value)
{
    if (value == nullptr)
    {
        return { nullptr, 0 };
    }

    std::uint64_t length = 0;
    while (value[length] != '\0')
    {
        ++length;
    }

    return { value, length };
}

#define BF_LOG_WRITE(LEVEL, CATEGORY, MESSAGE) \
    bfLogMessage( \
        LEVEL, \
        bfMakeStringView(CATEGORY), \
        bfMakeStringView(MESSAGE), \
        bfMakeStringView(__FILE__), \
        static_cast<std::uint32_t>(__LINE__) \
    )

#define BF_LOG_TRACE(MESSAGE) BF_LOG_WRITE(BF_LogLevel::BF_LOG_TRACE, "Bifrost", MESSAGE)
#define BF_LOG_DEBUG(MESSAGE) BF_LOG_WRITE(BF_LogLevel::BF_LOG_DEBUG, "Bifrost", MESSAGE)
#define BF_LOG_INFO(MESSAGE) BF_LOG_WRITE(BF_LogLevel::BF_LOG_INFO, "Bifrost", MESSAGE)
#define BF_LOG_WARNING(MESSAGE) BF_LOG_WRITE(BF_LogLevel::BF_LOG_WARNING, "Bifrost", MESSAGE)
#define BF_LOG_ERROR(MESSAGE) BF_LOG_WRITE(BF_LogLevel::BF_LOG_ERROR, "Bifrost", MESSAGE)
#define BF_LOG_CRITICAL(MESSAGE) BF_LOG_WRITE(BF_LogLevel::BF_LOG_CRITICAL, "Bifrost", MESSAGE)
#endif
