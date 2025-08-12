using NeuroCompote.Activation;
using NeuroCompote.Neuron;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NeuroCompote.Layer
{
    public class LayerFactory : ILayerFactory
    {
        public ILayer CreateLayer(List<INeuron> neurons)
        {
            return new Layer(neurons);
        }
    }
}
