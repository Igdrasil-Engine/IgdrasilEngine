#pragma once

namespace bifrost::utils
{
    template <typename From, typename To>
    class Converter
    {
    public:
        virtual ~Converter() = default;
        virtual To Convert(const From& from) = 0;
        virtual From Convert(const To& to) = 0;
    };
    
    template <typename From, typename MultipleFrom, typename To>
    class MultipleConverter
    {
    public:
        virtual ~MultipleConverter() = default;
        virtual To Convert(const From& from) = 0;
        virtual From Convert(const To& to) = 0;
        virtual To ConvertMultiple(const MultipleFrom& from) = 0;
        virtual MultipleFrom ConvertMultiple(const To& to) = 0;
    };
}
