#include "generated_bootstrap_payload.h"
#include <filesystem>
#include <fstream>
#include <iostream>
#include <stdexcept>
#include <string>
#include <vector>
#include <cstdlib>
#include <unistd.h>
#include <cerrno>
#include <cstring>
#ifndef IGDRASIL_SELF_CONTAINED
#define IGDRASIL_SELF_CONTAINED 0
#endif

namespace
{
    std::string ShellQuote(const std::string& value)
    {
        std::string result = "'";
        for (const auto character : value)
            result += character == '\'' ? "'\\''" : std::string(1, character);
        return result + "'";
    }

    void WriteFile(const std::filesystem::path& path, const unsigned char* bytes, std::size_t size)
    {
        std::ofstream stream(path, std::ios::binary | std::ios::trunc);
        stream.write(reinterpret_cast<const char*>(bytes), static_cast<std::streamsize>(size));
        if (!stream) throw std::runtime_error("Failed to extract bootstrap: " + path.string());
    }
}

int main(int argc, char* argv[])
{
    try
    {
        const auto base = std::filesystem::read_symlink("/proc/self/exe").parent_path();
#if !IGDRASIL_SELF_CONTAINED
        const auto bootstrap = base / ".igdrasil" / "bootstrap";
        std::filesystem::create_directories(bootstrap);
        const std::string name = bootloader_payload::kBootstrapAssemblyName;
        WriteFile(bootstrap / (name + ".dll"), bootloader_payload::kBootstrapDllBytes, bootloader_payload::kBootstrapDllSize);
        WriteFile(bootstrap / (name + ".deps.json"), bootloader_payload::kBootstrapDepsBytes, bootloader_payload::kBootstrapDepsSize);
        WriteFile(bootstrap / (name + ".runtimeconfig.json"), bootloader_payload::kBootstrapRuntimeConfigBytes, bootloader_payload::kBootstrapRuntimeConfigSize);
        for (const auto& file : bootloader_payload::kSupportFiles)
            if (file.name && file.bytes && file.size) WriteFile(bootstrap / file.name, file.bytes, file.size);
        for (const auto* external : bootloader_payload::kExternalSupportFileNames)
            if (external) std::filesystem::copy_file(base / external, bootstrap / external,
                std::filesystem::copy_options::overwrite_existing);
#endif
        if (setenv(bootloader_payload::kLaunchBaseDirectoryEnv, base.c_str(), 1) != 0)
            throw std::runtime_error("Failed to set launch base directory.");
        // Bundled assemblies resolve native libraries from the distribution directory.
        const auto* previousPath = std::getenv("LD_LIBRARY_PATH");
        const auto poclLibraries = base / "tools" / "pocl" / "lib";
        const auto libraryPath = base.string()
            + (std::filesystem::is_directory(poclLibraries) ? ":" + poclLibraries.string() : "")
            + (previousPath ? std::string(":") + previousPath : "");
        if (setenv("LD_LIBRARY_PATH", libraryPath.c_str(), 1) != 0)
            throw std::runtime_error("Failed to set native library search path.");
        std::filesystem::current_path(base);
#if IGDRASIL_SELF_CONTAINED
        std::string entry = (base / bootloader_payload::kBootstrapExecutablePath).string();
        std::vector<char*> arguments{entry.data()};
#else
        std::string entry = (bootstrap / (name + ".dll")).string();
        std::vector<char*> arguments{const_cast<char*>("dotnet"), entry.data()};
#endif
        for (int index = 1; index < argc; ++index) arguments.push_back(argv[index]);
        arguments.push_back(nullptr);
#if IGDRASIL_SELF_CONTAINED
        execv(entry.c_str(), arguments.data());
        const auto launchError = errno;
        if (launchError == EACCES)
            throw std::runtime_error("The packaged runtime is not executable. Restore its permissions with: chmod +x -- " + ShellQuote(entry));
        throw std::runtime_error("Failed to start packaged runtime " + ShellQuote(entry) + ": " + std::strerror(launchError)
            + ". Keep the complete runtime directory beside the launcher.");
#else
        execvp("dotnet", arguments.data());
        throw std::runtime_error("Failed to start dotnet. Install the .NET 8 runtime and add dotnet to PATH.");
#endif
    }
    catch (const std::exception& error)
    {
        std::cerr << "IgdrasilBootloader: " << error.what() << '\n';
        return 1;
    }
}
