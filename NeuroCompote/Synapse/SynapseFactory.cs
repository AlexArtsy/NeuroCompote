using NeuroCompote.Neuron;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NeuroCompote.Synapse
{
    public class SynapseFactory : ISynapseFactory
    {
        public ISynapse CreateSynapse(INeuron neuron, IWeightFactory weightFactory)
        {
            return new Synapse(neuron, weightFactory);
        }
    }
}
