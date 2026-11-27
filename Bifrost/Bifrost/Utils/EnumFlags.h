#pragma once
#ifdef _WIN32
#include <Windows.h>
#else
#include <type_traits>
#define DEFINE_ENUM_FLAG_OPERATORS(T) \
    constexpr T operator|(T a, T b) { using U = std::underlying_type_t<T>; return static_cast<T>(static_cast<U>(a) | static_cast<U>(b)); } \
    constexpr T operator&(T a, T b) { using U = std::underlying_type_t<T>; return static_cast<T>(static_cast<U>(a) & static_cast<U>(b)); } \
    constexpr T operator^(T a, T b) { using U = std::underlying_type_t<T>; return static_cast<T>(static_cast<U>(a) ^ static_cast<U>(b)); } \
    constexpr T operator~(T a) { using U = std::underlying_type_t<T>; return static_cast<T>(~static_cast<U>(a)); } \
    inline T& operator|=(T& a, T b) { return a = a | b; } \
    inline T& operator&=(T& a, T b) { return a = a & b; } \
    inline T& operator^=(T& a, T b) { return a = a ^ b; }
#endif
