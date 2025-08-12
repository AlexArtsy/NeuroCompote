using NeuroCompote.Neuron;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NeuroCompote.Layer
{
    public interface ILayerFactory
    {
        ILayer CreateLayer(List<INeuron> neurons);
    }
}
