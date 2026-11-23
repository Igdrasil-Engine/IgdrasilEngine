#pragma once
#include "../../Bifrost/Core/Shaders/ShaderProperties.h"
#include <Windows.h>
#include <filesystem>
#include <fstream>
#include <stdexcept>
namespace examples
{
    inline bifrost::ShaderProperties LoadShader(const char* name)
    {
        wchar_t executable[32768]{};
        const auto length = GetModuleFileNameW(nullptr, executable, 32768);
        if (!length || length >= 32768) throw std::runtime_error("Cannot resolve shader directory.");
        const auto path = std::filesystem::path(executable).parent_path() / name;
        std::ifstream file(path, std::ios::binary | std::ios::ate);
        if (!file) throw std::runtime_error("Missing shader: " + path.string());
        const auto size = static_cast<std::streamoff>(file.tellg());
        if (size <= 0 || size % 4) throw std::runtime_error("Invalid compiled shader: " + path.string());
        bifrost::ShaderProperties properties{};
        properties.codeFormat = "spirv";
        properties.code.resize(static_cast<size_t>(size));
        file.seekg(0);
        if (!file.read(reinterpret_cast<char*>(properties.code.data()), size)) throw std::runtime_error("Cannot read shader: " + path.string());
        return properties;
    }
}
