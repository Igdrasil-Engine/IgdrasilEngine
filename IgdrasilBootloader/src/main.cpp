#define WIN32_LEAN_AND_MEAN
#include <windows.h>

#include <filesystem>
#include <fstream>
#include <sstream>
#include <stdexcept>
#include <string>

#if __has_include("generated_bootstrap_payload.h")
#include "generated_bootstrap_payload.h"
#if defined(IGDRASIL_SELF_CONTAINED) && IGDRASIL_SELF_CONTAINED
#define IGDRASIL_HAS_EMBEDDED_BOOTSTRAP 0
#else
#define IGDRASIL_HAS_EMBEDDED_BOOTSTRAP 1
#endif
#else
#define IGDRASIL_HAS_EMBEDDED_BOOTSTRAP 0
#endif
#ifndef IGDRASIL_SELF_CONTAINED
#define IGDRASIL_SELF_CONTAINED 0
#endif

namespace
{
    std::wstring BuildCommandLine(const std::filesystem::path& entryDllPath, int argc, wchar_t* argv[])
    {
        std::wstring commandLine =
#if IGDRASIL_SELF_CONTAINED
            L"\"" + entryDllPath.wstring() + L"\"";
#else
            L"dotnet \"" + entryDllPath.wstring() + L"\"";
#endif
        for (int i = 1; i < argc; ++i)
        {
            commandLine += L" \"";
            commandLine += argv[i];
            commandLine += L"\"";
        }

        return commandLine;
    }

    std::filesystem::path PrepareBootstrapDirectory(const std::filesystem::path& baseDirectory)
    {
        const auto serviceDirectory = baseDirectory / L".igdrasil";
        const auto bootstrapDirectory = serviceDirectory / L"bootstrap";
        std::filesystem::create_directories(serviceDirectory);
        if (std::filesystem::exists(bootstrapDirectory))
            std::filesystem::remove_all(bootstrapDirectory);

        std::filesystem::create_directories(bootstrapDirectory);
        return bootstrapDirectory;
    }

    void WriteBinaryFile(const std::filesystem::path& path, const unsigned char* bytes, const std::size_t size)
    {
        std::ofstream stream(path, std::ios::binary | std::ios::trunc);
        if (!stream)
            throw std::runtime_error("Failed to create embedded bootstrap file.");

        stream.write(reinterpret_cast<const char*>(bytes), static_cast<std::streamsize>(size));
        if (!stream)
            throw std::runtime_error("Failed to write embedded bootstrap file.");
    }

    std::filesystem::path PrepareEmbeddedBootstrap(const std::filesystem::path& baseDirectory)
    {
#if !IGDRASIL_HAS_EMBEDDED_BOOTSTRAP
        (void)baseDirectory;
        throw std::runtime_error("Embedded bootstrap payload is unavailable.");
#else
        const auto bootstrapDirectory = PrepareBootstrapDirectory(baseDirectory);
        const auto bootstrapAssemblyName = std::wstring(bootloader_payload::kBootstrapAssemblyName);

        WriteBinaryFile(
            bootstrapDirectory / (bootstrapAssemblyName + L".dll"),
            bootloader_payload::kBootstrapDllBytes,
            bootloader_payload::kBootstrapDllSize);
        WriteBinaryFile(
            bootstrapDirectory / (bootstrapAssemblyName + L".deps.json"),
            bootloader_payload::kBootstrapDepsBytes,
            bootloader_payload::kBootstrapDepsSize);
        WriteBinaryFile(
            bootstrapDirectory / (bootstrapAssemblyName + L".runtimeconfig.json"),
            bootloader_payload::kBootstrapRuntimeConfigBytes,
            bootloader_payload::kBootstrapRuntimeConfigSize);

        for (std::size_t index = 0; index < bootloader_payload::kSupportFileCount; ++index)
        {
            const auto& file = bootloader_payload::kSupportFiles[index];
            if (file.name == nullptr || file.bytes == nullptr || file.size == 0)
                continue;

            WriteBinaryFile(bootstrapDirectory / file.name, file.bytes, file.size);
        }
        // Keep large ICU data DLLs app-local without compiling their bytes into the launcher.
        for (const auto* name : bootloader_payload::kExternalSupportFileNames)
            if (name) std::filesystem::copy_file(baseDirectory / name, bootstrapDirectory / name,
                std::filesystem::copy_options::overwrite_existing);

        return bootstrapDirectory / (bootstrapAssemblyName + L".dll");
#endif
    }

    void SetLaunchBaseDirectory(const std::filesystem::path& baseDirectory)
    {
#if IGDRASIL_HAS_EMBEDDED_BOOTSTRAP || IGDRASIL_SELF_CONTAINED
        if (!SetEnvironmentVariableW(
                bootloader_payload::kLaunchBaseDirectoryEnv,
                baseDirectory.c_str()))
        {
            throw std::runtime_error("Failed to set managed bootstrap launch directory.");
        }
#else
        (void)baseDirectory;
#endif
    }

    void RemoveLaunchBaseDirectory()
    {
#if IGDRASIL_HAS_EMBEDDED_BOOTSTRAP || IGDRASIL_SELF_CONTAINED
        SetEnvironmentVariableW(bootloader_payload::kLaunchBaseDirectoryEnv, nullptr);
#endif
    }
}

int wmain(int argc, wchar_t* argv[])
{
    try
    {
        const auto baseDirectory = std::filesystem::path(argv[0]).parent_path();
#if IGDRASIL_SELF_CONTAINED
        const auto entryDllPath = baseDirectory / bootloader_payload::kBootstrapExecutablePath;
        SetLaunchBaseDirectory(baseDirectory);
#elif IGDRASIL_HAS_EMBEDDED_BOOTSTRAP
        auto entryDllPath = PrepareEmbeddedBootstrap(baseDirectory);
        SetLaunchBaseDirectory(baseDirectory);
#else
        const auto entryDllPath = baseDirectory / L"IgdrasilManagedBootstrap.dll";
#endif

        if (!std::filesystem::exists(entryDllPath))
        {
            MessageBoxW(nullptr, L"Managed entry DLL was not found next to the bootloader.", L"IgdrasilBootloader", MB_ICONERROR | MB_OK);
            return 1;
        }

        auto commandLine = BuildCommandLine(entryDllPath, argc, argv);

        STARTUPINFOW startupInfo{};
        startupInfo.cb = sizeof(startupInfo);

        PROCESS_INFORMATION processInfo{};
        const auto created = CreateProcessW(
#if IGDRASIL_SELF_CONTAINED
            entryDllPath.c_str(),
#else
            nullptr,
#endif
            commandLine.data(),
            nullptr,
            nullptr,
            FALSE,
            0,
            nullptr,
            baseDirectory.c_str(),
            &startupInfo,
            &processInfo);

        RemoveLaunchBaseDirectory();

        if (!created)
        {
            MessageBoxW(nullptr, L"Failed to start dotnet for the managed game entry point.", L"IgdrasilBootloader", MB_ICONERROR | MB_OK);
            return static_cast<int>(GetLastError());
        }

        WaitForSingleObject(processInfo.hProcess, INFINITE);

        DWORD exitCode = 0;
        GetExitCodeProcess(processInfo.hProcess, &exitCode);
        CloseHandle(processInfo.hThread);
        CloseHandle(processInfo.hProcess);

        return static_cast<int>(exitCode);
    }
    catch (const std::exception& ex)
    {
        RemoveLaunchBaseDirectory();

        const std::string narrow(ex.what());
        const std::wstring message(narrow.begin(), narrow.end());
        MessageBoxW(nullptr, message.c_str(), L"IgdrasilBootloader", MB_ICONERROR | MB_OK);
        return 1;
    }
}
