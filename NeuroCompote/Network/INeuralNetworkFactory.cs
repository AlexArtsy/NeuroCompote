using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NeuroCompote.Network
{
    public interface INeuralNetworkFactory
    {
        INeuron CreateNetwork(int inputsCount, int[] layersConfig);
    }
}
