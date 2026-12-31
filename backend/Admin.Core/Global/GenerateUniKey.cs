using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Admin.Core.Global
{
    public  class GenerateUniKey
    {

        public static Guid GenerateUniqueKey()
        {
            var key = Guid.NewGuid();
            return key;

        }

    }
}
