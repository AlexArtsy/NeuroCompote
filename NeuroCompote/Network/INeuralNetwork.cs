using NeuroCompote.Layers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NeuroCompote.Network
{
    public interface INeuralNetwork
    {
        List<ILayer> Layers { get; }
        double[] Calculate(double[] inputs);
    }
}
