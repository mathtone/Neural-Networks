using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NeuralNetworks {
	public class NeuralNetwork {

		public List<Layer> Layers { get; } = new List<Layer>();

		public NeuralNetwork() { }

		public double[] Output => Layers.Last().Output;

		public virtual void Scramble(double min = 0, double max = 0) {
			foreach (Layer layer in Layers) {
				layer.Scramble(min, max);
			}
		}

		public virtual double[] Compute(double[] input) {
			var output = input;
			//Double[] output = new double[input.Length];
			//input.CopyTo(output,0);

			foreach (var layer in Layers) {
				output = layer.Compute(output);
			}

			return output;
		}
	}
}