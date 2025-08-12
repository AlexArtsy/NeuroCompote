using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NeuroCompote.Neurons
{
    public interface ISynapse
    {
        INeuron Neuron { get; set; }
        double Weight { get; set; }
        double GetValue();
    }
}
