#pragma once

#include <set>

namespace bifrost
{
    struct PhysicalDeviceFeatureQuery
    {
        bool includeDefaultFeatures = true;
        std::set<const char*> featureSets;
        std::set<const char*> requestedFeatureNames;
    };
}
