using Prism.Mvvm;

namespace Mathtone.MVVM {

	public class ViewModel : BindableBase {

	}

	public class ViewModel<T> : ViewModel {
		T item;

		public T Item {
			get { return item; }
			set { SetProperty(ref item, value); }
		}

		public ViewModel() {

		}

		public ViewModel(T item) {
			this.Item = item;
		}

		protected void SetProperty<T>(ref T storage, T value, params string[] propertyNames) {
			storage = value;
			foreach(var name in propertyNames) {
				base.OnPropertyChanged(new(name));
			}
		}
	}
}