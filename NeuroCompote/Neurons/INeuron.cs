using NeuroCompote.Activation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NeuroCompote.Neurons
{
    public interface INeuron
    {
        IActivation ActivationFunc { get; }
        List<ISynapse> Synapses { get; }
        double Output {  get; }
        double CalculateOutput();
    }
}
