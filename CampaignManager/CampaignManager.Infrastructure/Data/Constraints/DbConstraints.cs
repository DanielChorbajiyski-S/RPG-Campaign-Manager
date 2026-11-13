using System;
using System.Collections.Generic;
using System.Text;

namespace CampaignManager.Infrastructure.Data.Constraints
{
    public static class DbConstraints
    {
        public static class UserConstants 
        { 
            public const int maxDisplayName = 50;
            public const int maxUrlLength = 2048;
            public const int maxBioLength = 500;

        }
    }
}
