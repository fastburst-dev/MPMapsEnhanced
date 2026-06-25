using System;
using GTA;
using GTA.Native;

namespace MPMapsEnhanced
{
    public class MPMapsEnhanced : Script
    {
        public MPMapsEnhanced()
        {
            // 0x0888C3502DBBEEF5 = LOAD_MP_DLC_MAPS (undocumented native)
            Function.Call((Hash)0x0888C3502DBBEEF5, Array.Empty<InputArgument>());
        }
    }
}
