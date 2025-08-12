using NeuroCompote.Activation;
using NeuroCompote.Synapse;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NeuroCompote.Neuron
{
    public interface INeuronFactory
    {
        INeuron CreateNeuron(NeuronType type, List<ISynapse> synapses);
    }
}
