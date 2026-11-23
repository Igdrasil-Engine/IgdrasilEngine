#pragma once
#include "ComponentSwizzle.h"
namespace bifrost
{
    struct ComponentMapping
    {
        ComponentSwizzle r = ComponentSwizzle::Identity, g = ComponentSwizzle::Identity,
            b = ComponentSwizzle::Identity, a = ComponentSwizzle::Identity;
    };
}
