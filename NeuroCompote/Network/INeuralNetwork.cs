using NeuroCompote.Layer;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NeuroCompote.Network
{
    public interface INeuron
    {
        List<ILayer> Layers { get; }
        double[] Calculate(double[] inputs);
    }
}
