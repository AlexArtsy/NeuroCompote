using NeuroCompote.Utils;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NeuroCompote.Synapse
{
    public class WeightFactory : IWeightFactory
    {
        public double CreateWeight()
        {
            return RndGen.GetWeight();
        }
    }
}
