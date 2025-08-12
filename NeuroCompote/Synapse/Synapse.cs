using NeuroCompote.Neuron;
using NeuroCompote.Utils;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NeuroCompote.Synapse
{
    public class Synapse : ISynapse
    {
        public double Weight { get; set; }
        public INeuron Neuron { get; set; }

        public double GetValue()
        {
            return Neuron.Output;
        }

        public Synapse(INeuron neuron, IWeightFactory weightFactory)
        {
            Neuron = neuron;
            Weight = weightFactory.CreateWeight();
        }
    }
}
