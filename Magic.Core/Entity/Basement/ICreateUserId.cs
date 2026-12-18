using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Magic.Core.Entity.Basement
{
    public interface ICreateUserId
    {
        public long? CreatedUserId { get; set; }
    }
}
