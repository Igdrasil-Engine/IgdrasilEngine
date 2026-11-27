cmake_minimum_required(VERSION 3.20)
project(Bifrost LANGUAGES CXX)

find_package(Vulkan 1.4.357 REQUIRED)
find_package(glfw3 3.3 REQUIRED)
file(GLOB_RECURSE BIFROST_SOURCES CONFIGURE_DEPENDS
    "Bifrost/Core/*.cpp" "Bifrost/Vulkan/*.cpp" "Bifrost/Forge/*.cpp"
    "Bifrost/Interop/Forge/*.cpp" "Bifrost/Utils/*.cpp")
add_library(Bifrost SHARED ${BIFROST_SOURCES})
if(UNIX AND NOT CMAKE_SYSTEM_PROCESSOR MATCHES "^(x86_64|amd64|AMD64)$")
    message(FATAL_ERROR "The linux-x64 build requires an x64 toolchain")
endif()
target_compile_features(Bifrost PRIVATE cxx_std_17)
target_compile_definitions(Bifrost PRIVATE BIFROST_EXPORTS BIFROST_FORGE_EXPORTS)
target_link_libraries(Bifrost PRIVATE Vulkan::Vulkan glfw)
set_target_properties(Bifrost PROPERTIES BUILD_RPATH "$ORIGIN")
if(UNIX AND NOT APPLE)
    target_link_options(Bifrost PRIVATE "-Wl,--no-undefined")
    # Package the SONAME used by Bifrost next to it, as on Windows.
    add_custom_command(TARGET Bifrost POST_BUILD
        COMMAND ${CMAKE_COMMAND} -E copy_if_different
            $<TARGET_FILE:glfw> $<TARGET_FILE_DIR:Bifrost>/libglfw.so.3)
endif()
