using NeuroCompote.Utils;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NeuroCompote.Neurons
{
    public class Synapse : ISynapse
    {
        public double Weight { get; set; }
        public INeuron Neuron { get; set; }

        public double GetValue()
        {
            return this.Neuron.Output;
        }

        public Synapse(INeuron neuron)
        {
            this.Neuron = neuron;
            this.Weight = RndGen.GetWeight();
        }
    }
}
