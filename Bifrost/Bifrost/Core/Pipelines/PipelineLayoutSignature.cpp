#include "PipelineLayoutSignature.h"
namespace bifrost
{
    bool PipelineLayoutSignature::CompatiblePrefix(const PipelineLayoutSignature& other, size_t count) const
    {
        if (sets.size() < count || other.sets.size() < count || pushConstants.size() != other.pushConstants.size()) return false;
        for (size_t i = 0; i < pushConstants.size(); ++i)
        {
            const auto& a = pushConstants[i]; const auto& b = other.pushConstants[i];
            if (a.stages != b.stages || a.offset != b.offset || a.size != b.size) return false;
        }
        for (size_t i = 0; i < count; ++i)
        {
            if (sets[i].size() != other.sets[i].size()) return false;
            for (size_t j = 0; j < sets[i].size(); ++j)
            {
                const auto& a = sets[i][j]; const auto& b = other.sets[i][j];
                if (a.binding != b.binding || a.type != b.type || a.count != b.count || a.stages != b.stages) return false;
            }
        }
        return true;
    }
}
