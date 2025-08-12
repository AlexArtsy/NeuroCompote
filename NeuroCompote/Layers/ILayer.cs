using NeuroCompote.Neurons;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NeuroCompote.Layers
{
    public interface ILayer
    {
        List<INeuron> Neurons { get; }
        void Update();
    }
}
