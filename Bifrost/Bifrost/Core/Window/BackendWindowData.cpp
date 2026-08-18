#include "BackendWindowData.h"

using namespace bifrost;
BackendWindowData::~BackendWindowData()
{
    BackendWindowData::Close();
}

void BackendWindowData::Close()
{
}
