using NeuroCompote.Neurons;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NeuroCompote.Layers
{
    public class Layer : ILayer
    {
        public List<INeuron> Neurons { get; set; }

        public void Update()
        {
            this.Neurons.ForEach(n => n.CalculateOutput());
        }

        public Layer(List<INeuron> neurons)
        {
            this.Neurons = neurons;
        }
    }
}
