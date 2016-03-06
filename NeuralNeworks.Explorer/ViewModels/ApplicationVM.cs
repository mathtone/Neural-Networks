using Mathtone.MVVM;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NeuralNeworks.Explorer.ViewModels {
	public class ApplicationVM : ViewModel {
		string title;

		public string Title {
			get { return title; }
			set { base.SetProperty(ref title, value); }
		}

		public ClusteringDemoVM ClusteringDemo { get; }	= new ClusteringDemoVM();

		public ApplicationVM() {
			Title = "C# Neural Networks";
		}
	}
}