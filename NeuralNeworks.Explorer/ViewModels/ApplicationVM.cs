using Mathtone.MVVM;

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