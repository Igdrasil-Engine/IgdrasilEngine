#pragma once

namespace bifrost::utils
{
    template <typename From, typename To>
    class Converter
    {
    public:
        virtual ~Converter() = default;
        virtual To Convert(const From& from) { return nullptr; }
        virtual From Convert(const To& to) { return nullptr; }
    };
    
    template <typename From, typename MultipleFrom, typename To>
    class MultipleConverter
    {
    public:
        virtual ~MultipleConverter() = default;
        virtual To Convert(const From& from) { return nullptr; }
        virtual From Convert(const To& to) { return nullptr; }
        virtual To ConvertMultiple(const MultipleFrom& from) { return nullptr; }
        virtual MultipleFrom ConvertMultiple(const To& to) { return nullptr; }
    };
}
