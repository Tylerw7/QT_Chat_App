cmake_minimum_required(VERSION 3.21)

project(ChatClient VERSION 0.1 LANGUAGES CXX)

set(CMAKE_CXX_STANDARD 17)
set(CMAKE_CXX_STANDARD_REQUIRED ON)
set(CMAKE_EXPORT_COMPILE_COMMANDS ON)

find_package(Qt6 REQUIRED COMPONENTS Widgets)
qt_standard_project_setup()

qt_add_executable(ChatClient MACOSX_BUNDLE
    main.cpp
)

target_link_libraries(ChatClient PRIVATE Qt6::Widgets)