using NeuroCompote.Activation;
using NeuroCompote.Network;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NeuroCompote.Neurons
{
    public class NetworkInput : INeuron
    {
        public IActivation ActivationFunc => throw new NotImplementedException();

        public List<ISynapse> Synapses => throw new NotImplementedException();

        public double Output {  get; set; }

        public double CalculateOutput()
        {
            return this.Output;
        }
    }
}
