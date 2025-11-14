using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Classes
{
    public class PurchasableItem
    {
        private Guid Pid;

        public PurchasableItem(Guid Pid)
        {
            this.Pid = Pid;
        }

        public PurchasableItem()
        {
            this.Pid = Guid.NewGuid();
        }

        public Guid GetId()
        {
            return Pid;
        }
    }
}