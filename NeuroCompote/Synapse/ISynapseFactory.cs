using NeuroCompote.Neuron;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NeuroCompote.Synapse
{
    public interface ISynapseFactory
    {
        ISynapse CreateSynapse(INeuron neuron, IWeightFactory weightFactory);
    }
}
